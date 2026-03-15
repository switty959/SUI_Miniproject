using System.Collections;
using System.Linq;
using HurricaneVR.Framework.ControllerInput;
using HurricaneVR.Framework.Core.Grabbers;
using HurricaneVR.Framework.Core.Player;
using HurricaneVR.Framework.Core.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class PlayerMenu : MonoBehaviour
{

        [SerializeField] private CharacterController _characterController;
        [SerializeField] private Volume vignetteVolume;

        [SerializeField] private float amount = 1f;
        [SerializeField] private Slider vignetteSlider;

        [SerializeField] private GameObject watchMenuCanvas;
        [SerializeField] private Transform menuTransform;
        

        public HVRPlayerController Player;
        public HVRCameraRig CameraRig;
        public HVRPlayerInputs Inputs;

      
        public Slider TurnRateSlider;
        public Slider SnapTurnSlider;
        public TextMeshProUGUI TurnRateText;
        public TextMeshProUGUI SnapRateText;
        public Toggle SmoothTurnToggle;



        private void Start()
        {
            vignetteSlider.onValueChanged.AddListener(OnVignetteSliderValueChanged);
            watchMenuCanvas.SetActive(false);
            if (!Player)
            {
                Player = GameObject.FindObjectsOfType<HVRPlayerController>().FirstOrDefault(e => e.gameObject.activeInHierarchy);
            }

            if (Player)
            {
                if (!CameraRig)
                {
                    CameraRig = Player.GetComponentInChildren<HVRCameraRig>();
                }

                if (!Inputs)
                {
                    Inputs = Player.GetComponentInChildren<HVRPlayerInputs>();
                }



                TurnRateSlider.value = Player.SmoothTurnSpeed;
                SnapTurnSlider.value = Player.SnapAmount;

                TurnRateText.text = Player.SmoothTurnSpeed.ToString();
                SnapRateText.text = Player.SnapAmount.ToString();

                SmoothTurnToggle.isOn = Player.RotationType == RotationType.Smooth;

                TurnRateSlider.onValueChanged.AddListener(OnTurnRateChanged);
                SnapTurnSlider.onValueChanged.AddListener(OnSnapTurnRateChanged);
                SmoothTurnToggle.onValueChanged.AddListener(OnSmoothTurnChanged);
            }
        }
        
        private void Update()
        {
            var moveSpeed = _characterController.velocity.magnitude;
            vignetteVolume.profile.TryGet<Vignette>(out var vignette);
            if (vignette != null)
            {
                vignette.intensity.Override(Mathf.Lerp(vignette.intensity.value, moveSpeed*amount, Time.deltaTime * 5f));
            }
        }
        
        public void ToggleWatchMenu()
        {
            Debug.Log("Toggling watch menu");
            transform.position = menuTransform.position;
            transform.rotation = menuTransform.rotation;
            watchMenuCanvas.SetActive(!watchMenuCanvas.activeSelf);
        }
        

        public void MainMenu()
        {
            StartCoroutine(ResetToMainMenu());
        }

        private IEnumerator ResetToMainMenu()
        {
            // Step 1: Destroy everything in DontDestroyOnLoad *except* the watch menu
            foreach (var obj in FindObjectsByType<GameObject>(sortMode: FindObjectsSortMode.None))
            {
                if (obj != gameObject)
                {
                    Destroy(obj);
                }
            }
            var loadOp = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(1);
            yield return new WaitUntil(() => loadOp.isDone);
            Destroy(gameObject);
        }


        public void Quit()
        {
            Application.Quit();
        }


        /*private bool _wasButtonPressed = false;
        private float _lastToggleTime = 0f;
        public float toggleCooldown = 0.5f;

        private void Update()
        {
            var isPressed = _globalInputs.LeftMenuButtonState.Active;

            if (!_wasButtonPressed && isPressed && Time.time - _lastToggleTime > toggleCooldown)
            {
                Debug.Log("Clickity click");
                ToggleWatchMenu();
                _lastToggleTime = Time.time;
            }

            _wasButtonPressed = isPressed;
        }*/

    private void OnVignetteSliderValueChanged(float value)
    {
        amount = value;
    }
    



        public void CalibrateHeight()
        {
            if (CameraRig)
                CameraRig.Calibrate();
        }






        public void OnTurnRateChanged(float rate)
        {
            Player.SmoothTurnSpeed = rate;
            TurnRateText.text = Player.SmoothTurnSpeed.ToString();
        }

        public void OnSnapTurnRateChanged(float rate)
        {
            Player.SnapAmount = rate;
            SnapRateText.text = Player.SnapAmount.ToString();
        }

        public void OnSmoothTurnChanged(bool smooth)
        {
            Player.RotationType = smooth ? RotationType.Smooth : RotationType.Snap;
        }


        
        


    
}