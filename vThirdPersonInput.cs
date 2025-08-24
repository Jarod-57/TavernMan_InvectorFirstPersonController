using System.Collections;
using UnityEngine;

namespace Invector.vCharacterController
{
    public class vThirdPersonInput : MonoBehaviour
    {
        #region Variables       

        [Header("Controller Input")]
        [HideInInspector] public string horizontalInput = "Horizontal";
        [HideInInspector] public string verticallInput = "Vertical";
        public KeyCode jumpInput = KeyCode.Space;
        public KeyCode grabInput = KeyCode.G;
        public KeyCode talkInput = KeyCode.T;
        //public KeyCode strafeInput = KeyCode.Tab;
        // public KeyCode sprintInput = KeyCode.LeftShift;

        [Header("Camera Input")]
        [HideInInspector] public string rotateCameraXInput = "Mouse X";
        [HideInInspector] public string rotateCameraYInput = "Mouse Y";

        [HideInInspector] public vThirdPersonController cc;
        [HideInInspector] public vThirdPersonCamera tpCamera;
        [HideInInspector] public Camera cameraMain;

        private bool inputEnabled = true;


        public static vThirdPersonInput Instance { get; private set; }

        #endregion

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple vThirdPersonInput instances detected. Keeping the first one.");
                return;
            }
            Instance = this;
        }

        protected virtual void Start()
        {
            InitilizeController();
            InitializeTpCamera();
        }

        protected virtual void FixedUpdate()
        {
            cc.UpdateMotor();               // updates the ThirdPersonMotor methods

            if (!cc.isInDialogue)
            {

                cc.ControlLocomotionType();     // handle the controller locomotion type and movespeed
                cc.ControlRotationType();       // handle the controller rotation type
            }
        }

        protected virtual void Update()
        {
            InputHandle();                  // update the input methods
            cc.UpdateAnimator();            // updates the Animator Parameters
        }

        public virtual void OnAnimatorMove()
        {
            if (cc != null && cc.isInDialogue) return;

            cc.ControlAnimatorRootMotion(); // handle root motion animations 
        }

        #region Basic Locomotion Inputs

        protected virtual void InitilizeController()
        {
            cc = GetComponent<vThirdPersonController>();

            if (cc != null)
                cc.Init();
        }

        protected virtual void InitializeTpCamera()
        {
            if (tpCamera == null)
            {
                tpCamera = FindObjectOfType<vThirdPersonCamera>();
                if (tpCamera == null)
                    return;
                if (tpCamera)
                {
                    tpCamera.SetMainTarget(this.transform);
                    tpCamera.Init();
                }
            }
        }

        protected virtual void InputHandle()
        {
            if (!InputEnabled) return;

            MoveInput();
            CameraInput();
            // SprintInput();
            // StrafeInput();
            JumpInput();
            //GrabInput();
            TalkInput();
        }

        public virtual void MoveInput()
        {
            cc.input.x = Input.GetAxis(horizontalInput);
            cc.input.z = Input.GetAxis(verticallInput);
        }

        protected virtual void CameraInput()
        {
            if (!cameraMain)
            {
                if (!Camera.main) Debug.Log("Missing a Camera with the tag MainCamera, please add one.");
                else
                {
                    cameraMain = Camera.main;
                    cc.rotateTarget = cameraMain.transform;
                }
            }

            if (cameraMain)
            {
                cc.UpdateMoveDirection(cameraMain.transform);
            }

            if (tpCamera == null)
                return;

            var Y = Input.GetAxis(rotateCameraYInput);
            var X = Input.GetAxis(rotateCameraXInput);

            tpCamera.RotateCamera(X, Y);
        }

        /*protected virtual void StrafeInput()
        {
            if (Input.GetKeyDown(strafeInput))
                cc.Strafe();
        }*/

        protected virtual void SprintInput()
        {
            /*if (Input.GetKeyDown(sprintInput))
                cc.Sprint(true);
            else if (Input.GetKeyUp(sprintInput))
                cc.Sprint(false);*/
        }

        /// <summary>
        /// Conditions to trigger the Jump animation & behavior
        /// </summary>
        /// <returns></returns>
        protected virtual bool JumpConditions()
        {
            return cc.isGrounded && cc.GroundAngle() < cc.slopeLimit && !cc.isJumping && !cc.stopMove;
        }

        /// <summary>
        /// Input to trigger the Jump 
        /// </summary>
        protected virtual void JumpInput()
        {
            if (Input.GetKeyDown(jumpInput) && JumpConditions())
                cc.Jump();
        }

        #endregion

        #region Miscellaneous inputs

        protected virtual void GrabInput()
        {
            if (Input.GetKeyDown(grabInput)) cc.Grab();
        }

        protected virtual void TalkInput()
        {
            if (Input.GetKeyDown(talkInput)) cc.Talk();
        }

        #endregion

        #region Canvas Managing

        public void FreezeInputs()
        {
            inputEnabled = false;

            if (cc != null)
            {
                cc.input = Vector3.zero;
                cc.inputSmooth = Vector3.zero;
                cc.moveDirection = Vector3.zero;
                cc.isSprinting = false;
                cc.isJumping = false;
            }
        }

        public IEnumerator FreezeInputsAndMoveToAnchor(PlayerDialAnchor playerDialAnchor)
        {
            FreezeInputs();
            cc.BeginDialogueLock();

            yield return cc.MoveSmoothToDialogueAnchor(playerDialAnchor);

            cc.transform.position = playerDialAnchor.transform.position;
            cc.transform.rotation = Quaternion.LookRotation(playerDialAnchor.transform.forward);

            var rb = cc.GetComponent<Rigidbody>();
            if (rb)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }


        public void UnfreezeInputs()
        {
            inputEnabled = true;
            if (cc != null) cc.EndDialogueLock();
        }

        #endregion

        public bool InputEnabled { get => inputEnabled; set => inputEnabled = value; }
    }
}