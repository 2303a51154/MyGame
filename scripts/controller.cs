using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class controller : MonoBehaviour
{
    internal enum driveType {
        frontWheelDrive,
        rearWheelDrive,
        allWheelDrive
    }
    [SerializeField] private driveType drive;

    private GameManager manager;
    private inputManager IM;
    private carEffects CarEffects;
    [HideInInspector] public bool test;

    [Header("Variables")]
    public float handBrakeFrictionMultiplier = 2f;
    public float maxRPM, minRPM;
    public float[] gears;
    public float[] gearChangeSpeed;
    public AnimationCurve enginePower;

    [HideInInspector] public int gearNum = 1;
    [HideInInspector] public bool playPauseSmoke = false, hasFinished;
    [HideInInspector] public float KPH;
    [HideInInspector] public float engineRPM;
    [HideInInspector] public bool reverse = false;
    [HideInInspector] public float nitrusValue;
    [HideInInspector] public bool nitrusFlag = false;

    private GameObject wheelMeshes, wheelColliders;
    private WheelCollider[] wheels = new WheelCollider[4];
    private GameObject[] wheelMesh = new GameObject[4];
    private GameObject centerOfMass;
    private Rigidbody rigidbody;

    private float brakeInput;
    public float brakeForce = 3000f;

    public int carPrice;
    public string carName;
    private float smoothTime = 0.09f;

    private float radius = 6, brakPower = 0, DownForceValue = 10f, wheelsRPM, lastValue, horizontal, vertical, totalPower;
    private bool flag = false;

    private void Awake() {
        if (SceneManager.GetActiveScene().name == "awakeScene") return;
        getObjects();
        StartCoroutine(timedLoop());
    }

    private void Update() {
        if (SceneManager.GetActiveScene().name == "awakeScene") return;
        if (hasFinished) return; 

        horizontal = IM.horizontal;
        vertical = IM.vertical;
        brakeInput = Input.GetKey(KeyCode.Space) ? 1f : 0f; 

        lastValue = engineRPM;

        addDownForce();
        animateWheels();
        steerVehicle();
        calculateEnginePower();
        CheckFall(); 

        if (gameObject.tag == "AI") return;

        adjustTraction();
        activateNitrus();
    }

    private void CheckFall() {
        if (transform.position.y < -50f && !hasFinished) {
            TriggerGameOver();
        }
    }

    private void OnCollisionEnter(Collision collision) {
        if (Time.timeSinceLevelLoad < 2f) return;

        bool hitTarget = collision.gameObject.CompareTag("Obstacle") || collision.gameObject.CompareTag("AI");

        if (hitTarget && !hasFinished) {
            if (collision.relativeVelocity.magnitude > 8f) {
                TriggerGameOver();
            }
        }
    }

    private void TriggerGameOver() {
        if (hasFinished) return;
        hasFinished = true; 
        rigidbody.linearVelocity = Vector3.zero;
        rigidbody.angularVelocity = Vector3.zero;
        rigidbody.isKinematic = true; 
        
        if (manager != null) {
            manager.OnGameOver();
        }
    }

    private void calculateEnginePower() {
        wheelRPM();
        if (vertical != 0) rigidbody.linearDamping = 0.005f;
        if (vertical == 0) rigidbody.linearDamping = 0.1f;

        totalPower = 3.6f * enginePower.Evaluate(engineRPM) * (vertical);

        float velocity = 0.0f;
        if (engineRPM >= maxRPM || flag) {
            engineRPM = Mathf.SmoothDamp(engineRPM, maxRPM - 500, ref velocity, 0.05f);
            flag = (engineRPM >= maxRPM - 450);
        }
        else {
            int safeGearIdx = Mathf.Clamp(gearNum, 0, gears.Length - 1);
            engineRPM = Mathf.SmoothDamp(engineRPM, 1000 + (Mathf.Abs(wheelsRPM) * 3.6f * (gears[safeGearIdx])), ref velocity, smoothTime);
        }

        if (engineRPM >= maxRPM + 1000) engineRPM = maxRPM + 1000;
        moveVehicle();
        shifter();
    }

    private void moveVehicle() {
        brakeVehicle(); 
        foreach (var wheel in wheels) {
            wheel.brakeTorque = brakPower;
        }

        if (drive == driveType.allWheelDrive) {
            for (int i = 0; i < wheels.Length; i++) wheels[i].motorTorque = totalPower / 4;
        }
        else if (drive == driveType.rearWheelDrive) {
            wheels[2].motorTorque = wheels[3].motorTorque = totalPower / 2;
        }
        else {
            wheels[0].motorTorque = wheels[1].motorTorque = totalPower / 2;
        }
        KPH = rigidbody.linearVelocity.magnitude * 3.6f;
    }

    private void brakeVehicle() {
        if (brakeInput > 0) brakPower = brakeForce;
        else if (vertical < 0) brakPower = brakeForce * 0.5f;
        else if (vertical == 0) brakPower = 50f;
        else brakPower = 0f;
    }

    private void steerVehicle() {
        float steerAngle = horizontal * radius; 
        wheels[0].steerAngle = wheels[1].steerAngle = steerAngle;
    }

    private void wheelRPM() {
        float sum = 0;
        for (int i = 0; i < 4; i++) sum += wheels[i].rpm;
        wheelsRPM = sum / 4;
    }

    private void shifter() {
        if (gearChangeSpeed.Length > 0 && gears.Length > 0) {
            if (gearNum < gearChangeSpeed.Length && gearNum < gears.Length - 1) {
                if (KPH >= gearChangeSpeed[gearNum]) gearNum++;
            }
            if (gearNum > 1) {
                if (KPH < gearChangeSpeed[gearNum - 1]) gearNum--;
            }
        }
    }

    private void animateWheels() {
        for (int i = 0; i < 4; i++) {
            Quaternion rot; Vector3 pos;
            wheels[i].GetWorldPose(out pos, out rot);
            wheelMesh[i].transform.position = pos;
            wheelMesh[i].transform.rotation = rot;
        }
    }

    private void addDownForce() {
        rigidbody.AddForce(-transform.up * DownForceValue * rigidbody.linearVelocity.magnitude);
    }

    private void adjustTraction() { }
    private void activateNitrus() { }

    private void getObjects() {
        IM = GetComponent<inputManager>();
        GameObject gm = GameObject.FindGameObjectWithTag("gameManager");
        if(gm != null) manager = gm.GetComponent<GameManager>();
        CarEffects = GetComponent<carEffects>();
        rigidbody = GetComponent<Rigidbody>();

        wheelColliders = transform.Find("wheelColliders").gameObject;
        wheelMeshes = transform.Find("wheelMeshes").gameObject;

        for (int i = 0; i < 4; i++) {
            wheels[i] = wheelColliders.transform.Find(i.ToString()).GetComponent<WheelCollider>();
            wheelMesh[i] = wheelMeshes.transform.Find(i.ToString()).gameObject;
        }

        centerOfMass = transform.Find("mass").gameObject;
        rigidbody.centerOfMass = centerOfMass.transform.localPosition;
    }

    IEnumerator timedLoop() {
        while (true) {
            yield return new WaitForSeconds(0.7f);
        }
    }
} // <--- THIS BRACE MUST BE THE VERY LAST THING IN THE FILE