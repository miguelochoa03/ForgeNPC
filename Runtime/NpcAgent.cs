using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace ForgeNPC
{
    [DisallowMultipleComponent]
    [AddComponentMenu("ForgeNPC/NPC Agent")]
    public class NpcAgent : MonoBehaviour
    {
        static readonly Color RouteColor = new Color(1f, 0.55f, 0.1f, 0.95f);

        public NpcBrain brain;
        public NamedPoint[] points = Array.Empty<NamedPoint>();
        public string status = "not started";
        public int stepIndex;

        /// <summary>Scratch space for the step that is running. Reset before each step begins.</summary>
        [NonSerialized] public StepClock clock;

        /// <summary>Raised by a "Say" step: the line and how long it shows.</summary>
        public event Action<string, float> Said;

        /// <summary>Raised by a "Send signal" step.</summary>
        public event Action<string> Signaled;

        static int _nextRuntimeId = 1;

        public string CurrentStateName { get; private set; } = "";
        public BrainState CurrentState => _state;
        public float TimeInState => _state != null ? Time.time - _stateEnteredAt : 0f;

        /// <summary>Stable id for this play session. Used by the Role Director.</summary>
        public int RuntimeId { get; private set; }

        /// <summary>How many times the current state has run its whole step list.</summary>
        public int LoopsInState { get; private set; }

        /// <summary>Editor only: the last state change and the reaction that caused it.</summary>
        public string LastSwitch { get; private set; } = "";

        public Health Health
        {
            get
            {
                if (!_healthLooked)
                {
                    _health = GetComponent<Health>();
                    _healthLooked = true;
                }

                return _health;
            }
        }

        BrainState _state;
        float _stateEnteredAt;
        int _runningStep = -1;
        string _reportedMissing;
        bool _sensorsDirty = true;
        bool _navFailed;
        bool _healthLooked;
        Health _health;
        NpcSensor[] _sensors = Array.Empty<NpcSensor>();

        NavMeshPath _path;
        Vector3[] _corners = Array.Empty<Vector3>();
        int _cornerCount;
        int _cornerIndex;
        Vector3 _pathGoal;
        bool _hasPath;
        Dictionary<int, bool> _chanceRolls;
        Dictionary<string, object> _inputs;

        public void SetInput(int step, string port, object value)
        {
            if (_inputs == null)
                _inputs = new Dictionary<string, object>();
            _inputs[step + ":" + port] = value;
        }

        public string Input(string port, string fallback)
        {
            if (_inputs != null && _inputs.TryGetValue(_runningStep + ":" + port, out object value) && value is string text && !string.IsNullOrEmpty(text))
                return text;
            return fallback;
        }

        void Awake()
        {
            RuntimeId = _nextRuntimeId++;
        }

        void Start()
        {
            stepIndex = 0;
            _runningStep = -1;
            RefreshSensors();

            if (brain == null)
            {
                Stop("Assign a route.");
                return;
            }

            BrainState state = brain.FindState(brain.startingState);
            if (state == null)
            {
                Stop("No state named " + brain.startingState);
                return;
            }

            EnterState(state, 0);
            SetStatus(state.stateName);
        }

        void OnValidate()
        {
            _sensorsDirty = true;
            _healthLooked = false;
            _runningStep = -1;
            _hasPath = false;
        }

        void Update()
        {
            if (_sensorsDirty)
                RefreshSensors();

            if (_state == null)
                return;

            if (TryTransition())
                return;

            RunStep();
        }

        public void Stop(string reason)
        {
            SetStatus(reason);
            enabled = false;
        }

        public void Say(string line, float seconds)
        {
            Action<string, float> said = Said;
            if (said != null)
                said.Invoke(line, seconds);
        }

        public void Signal(string signalName)
        {
            Action<string> signaled = Signaled;
            if (signaled != null)
                signaled.Invoke(signalName);
        }

        public void MarkSensorsDirty()
        {
            _sensorsDirty = true;
        }

        public void RefreshSensors()
        {
            _sensors = GetComponentsInChildren<NpcSensor>(true);
            _sensorsDirty = false;
        }

        public NpcSensor FindSensor(string sensorName)
        {
            if (_sensorsDirty)
                RefreshSensors();
            if (_sensors == null || string.IsNullOrEmpty(sensorName))
                return null;

            for (int i = 0; i < _sensors.Length; i++)
            {
                NpcSensor sensor = _sensors[i];
                if (sensor != null && sensor.sensorName == sensorName)
                    return sensor;
            }

            return null;
        }

        public Transform FindPoint(string pointName)
        {
            if (points == null || string.IsNullOrEmpty(pointName))
                return null;

            for (int i = 0; i < points.Length; i++)
            {
                NamedPoint named = points[i];
                if (named != null && named.name == pointName)
                    return named.point;
            }

            return null;
        }

        public bool TryGetPlace(string placeName, out Vector3 position)
        {
            Transform point = FindPoint(placeName);
            if (point == null)
            {
                position = default;
                ReportMissing(string.IsNullOrEmpty(placeName) ? "a place name" : "place " + placeName);
                return false;
            }

            position = point.position;
            return true;
        }

        /// <summary>
        /// The last spot a sensor noticed something. Still answers after the target is lost,
        /// so an NPC can walk to where it last saw or heard something.
        /// </summary>
        public bool TryGetSensorPoint(string sensorName, out Vector3 position, out Transform target)
        {
            NpcSensor sensor = FindSensor(sensorName);
            if (sensor == null)
            {
                position = default;
                target = null;
                ReportMissing(string.IsNullOrEmpty(sensorName) ? "a sensor name" : "sensor " + sensorName);
                return false;
            }

            if (!sensor.HasLastPosition)
            {
                position = default;
                target = null;
                return false;
            }

            position = sensor.TargetPosition;
            target = sensor.Target;
            return true;
        }

        public bool TryGetAim(StepAim aim, string placeName, string sensorName, out Vector3 position, out Transform ignore)
        {
            if (aim == StepAim.Sensor)
                return TryGetSensorPoint(sensorName, out position, out ignore);

            ignore = null;
            return TryGetPlace(placeName, out position);
        }

        // Status text is a debugging aid. Calls to these two compile away outside the Editor,
        // so a build pays nothing for them.
        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        public void ReportMissing(string what)
        {
            if (string.Equals(_reportedMissing, what, StringComparison.Ordinal))
                return;

            _reportedMissing = what;
            SetStatus("Missing " + what);
        }

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        public void SetStatus(string value)
        {
            if (!string.Equals(status, value, StringComparison.Ordinal))
                status = value;
        }

        public void LookToward(Vector3 worldPoint)
        {
            Vector3 flat = worldPoint - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.0001f)
                return;

            Quaternion look = Quaternion.LookRotation(flat);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, look, 360f * Time.deltaTime);
        }

        public bool MoveToward(Vector3 destination, float stopDistance, Transform ignore, StepMotion motion)
        {
            Vector3 flat = new Vector3(destination.x, transform.position.y, destination.z);
            float stop = stopDistance > 0f ? stopDistance : 0f;
            if (HorizontalSqr(transform.position, flat) <= stop * stop)
                return true;

            float moveSpeed = motion.speed > 0f ? motion.speed : 0f;
            if (motion.movement == MoveMode.Straight)
                return MoveStraight(flat, stop, moveSpeed);

            if (motion.movement == MoveMode.NavMeshIfBlocked && !IsBlocked(flat, ignore))
                return MoveStraight(flat, stop, moveSpeed);

            return MoveOnNavMesh(flat, stop, moveSpeed);
        }

        void OnDisable()
        {
            if (RoleDirector.Instance != null)
                RoleDirector.Instance.ReleaseAll(this);
        }

        void EnterState(BrainState state, int entryStep)
        {
            if (RoleDirector.Instance != null)
                RoleDirector.Instance.ReleaseAll(this);

            _state = state;
            CurrentStateName = state.stateName;
            stepIndex = Mathf.Max(0, entryStep);
            _runningStep = -1;
            _stateEnteredAt = Time.time;
            LoopsInState = 0;
            _reportedMissing = null;
            _hasPath = false;
            if (_chanceRolls != null)
                _chanceRolls.Clear();
            if (_inputs != null)
                _inputs.Clear();
        }

        /// <summary>
        /// One roll per key for the current state visit. Chance checks use this so a shared
        /// route does not share its random outcomes across NPCs.
        /// </summary>
        public bool RollChance(int key, float percent)
        {
            if (_chanceRolls == null)
                _chanceRolls = new Dictionary<int, bool>(4);

            if (_chanceRolls.TryGetValue(key, out bool known))
                return known;

            bool result = UnityEngine.Random.value * 100f < percent;
            _chanceRolls[key] = result;
            return result;
        }

        public bool ClaimRole(string role)
        {
            RoleDirector director = RoleDirector.Instance;
            return director == null || director.TryClaim(role, this);
        }

        bool TryTransition()
        {
            BrainCheck[] checks = _state.checks;
            if (checks == null || checks.Length == 0)
                return false;

            float timeInState = Time.time - _stateEnteredAt;
            for (int i = 0; i < checks.Length; i++)
            {
                BrainCheck check = checks[i];
                string toState = _state.checkTargets != null && i < _state.checkTargets.Length ? _state.checkTargets[i] : "";
                if (check == null || string.IsNullOrEmpty(toState))
                    continue;
                if (!check.Evaluate(this, timeInState))
                    continue;

                BrainState next = brain.FindState(toState);
                if (next == null)
                {
                    ReportMissing("state " + toState);
                    continue;
                }

                int entry = _state.checkEntry != null && i < _state.checkEntry.Length ? _state.checkEntry[i] : 0;
                NoteSwitch(_state, next, check);
                EnterState(next, entry);
                return true;
            }

            return false;
        }

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        void NoteSwitch(BrainState from, BrainState to, BrainCheck check)
        {
            LastSwitch = from.stateName + " -> " + to.stateName + " because " + check.Describe();
            SetStatus(LastSwitch);
        }

        void RunStep()
        {
            BrainStep[] steps = _state.steps;
            if (steps == null || steps.Length == 0)
                return;

            if (stepIndex >= steps.Length)
            {
                SetStatus(CurrentStateName + " / finished");
                return;
            }

            if (stepIndex < 0)
                stepIndex = 0;

            BrainStep step = steps[stepIndex];
            if (step == null)
            {
                Advance(steps.Length);
                return;
            }

            if (_runningStep != stepIndex)
            {
                _runningStep = stepIndex;
                _reportedMissing = null;
                _hasPath = false;
                clock = default;
                BlockPorts.ApplyInputs(this, _state, stepIndex, step);
                step.Begin(this);
                SetStatus(CurrentStateName + " / " + step.Title);
            }

            if (!step.Tick(this))
                return;

            if (FollowFlow(stepIndex))
                return;

            Advance(steps.Length);
        }

        bool FollowFlow(int fromStep)
        {
            FlowLink[] links = _state.flow;
            if (links == null)
                return false;

            for (int i = 0; i < links.Length; i++)
            {
                if (links[i].fromStep != fromStep)
                    continue;

                stepIndex = links[i].toStep;
                _runningStep = -1;
                return true;
            }

            return false;
        }

        void Advance(int stepCount)
        {
            stepIndex++;
            _runningStep = -1;
            if (stepIndex < stepCount)
                return;

            LoopsInState++;
            if (_state.repeatSteps)
                stepIndex = 0;
        }

        bool MoveStraight(Vector3 flatDestination, float stop, float moveSpeed)
        {
            transform.position = Vector3.MoveTowards(transform.position, flatDestination, moveSpeed * Time.deltaTime);
            LookToward(flatDestination);
            return HorizontalSqr(transform.position, flatDestination) <= stop * stop;
        }

        bool MoveOnNavMesh(Vector3 flatDestination, float stop, float moveSpeed)
        {
            if (_path == null)
                _path = new NavMeshPath();

            bool goalMoved = !_hasPath || HorizontalSqr(_pathGoal, flatDestination) > 0.36f;
            if (goalMoved)
            {
                _pathGoal = flatDestination;
                _hasPath = false;
                if (NavMesh.SamplePosition(transform.position, out NavMeshHit startHit, 2f, NavMesh.AllAreas)
                    && NavMesh.SamplePosition(flatDestination, out NavMeshHit endHit, 2f, NavMesh.AllAreas)
                    && NavMesh.CalculatePath(startHit.position, endHit.position, NavMesh.AllAreas, _path)
                    && _path.status != NavMeshPathStatus.PathInvalid)
                {
                    if (_corners.Length < 8)
                        _corners = new Vector3[16];
                    _cornerCount = _path.GetCornersNonAlloc(_corners);
                    if (_cornerCount == _corners.Length)
                    {
                        Array.Resize(ref _corners, _corners.Length + 8);
                        _cornerCount = _path.GetCornersNonAlloc(_corners);
                    }

                    _cornerIndex = _cornerCount > 1 ? 1 : 0;
                    _hasPath = _cornerCount > 1;
                    _navFailed = false;
                }
                else if (!_navFailed)
                {
                    _navFailed = true;
                    SetStatus("No NavMesh here. Walking straight.");
                }
            }

            if (!_hasPath)
                return MoveStraight(flatDestination, stop, moveSpeed);

            if (_cornerIndex >= _cornerCount)
                return MoveStraight(flatDestination, stop, moveSpeed);

            Vector3 corner = _corners[_cornerIndex];
            corner.y = transform.position.y;
            transform.position = Vector3.MoveTowards(transform.position, corner, moveSpeed * Time.deltaTime);
            LookToward(corner);
            if (HorizontalSqr(transform.position, corner) <= 0.05f)
                _cornerIndex++;

            return HorizontalSqr(transform.position, flatDestination) <= stop * stop;
        }

        bool IsBlocked(Vector3 flatDestination, Transform ignore)
        {
            Vector3 origin = transform.position + Vector3.up * 0.6f;
            Vector3 destination = flatDestination + Vector3.up * 0.6f;
            Vector3 delta = destination - origin;
            float distance = delta.magnitude;
            if (distance < 0.2f)
                return false;

            if (!Physics.Raycast(origin, delta / distance, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
                return false;

            Transform hitTransform = hit.transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform))
                return false;
            if (ignore != null && (hitTransform == ignore || hitTransform.IsChildOf(ignore) || ignore.IsChildOf(hitTransform)))
                return false;

            return true;
        }

        static float HorizontalSqr(Vector3 a, Vector3 b)
        {
            float x = a.x - b.x;
            float z = a.z - b.z;
            return x * x + z * z;
        }

        void OnDrawGizmosSelected()
        {
            if (brain == null)
                return;

            BrainState state = brain.FindState(brain.startingState);
            if (state == null || state.steps == null)
                return;

            Vector3 from = transform.position;
            Gizmos.color = RouteColor;
            for (int i = 0; i < state.steps.Length; i++)
            {
                if (!(state.steps[i] is GoToStep go) || go.aim != StepAim.Place)
                    continue;

                Transform point = FindPoint(go.placeName);
                if (point == null)
                    continue;

                Vector3 to = point.position;
                to.y = from.y;
                Gizmos.DrawLine(from, to);
                Gizmos.DrawWireSphere(to, go.stopDistance > 0.15f ? go.stopDistance : 0.15f);
                from = to;
            }
        }
    }
}
