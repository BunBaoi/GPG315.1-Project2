using UnityEngine;
using UnityEditor;
using System;
using Unity.VisualScripting;
using TMPro;

public class CameraControl_API : EditorWindow
{
    [MenuItem("Window/Camera Manager")]
    public static void ShowWinodw()
    {
        GetWindow<CameraControl_API>("Camera Manager");
    }

    public CameraStatus cameraStatus;
    public Camera cameraObject;
    public Camera secondaryCameraObject;
    public Camera projection;
    public Vector3 cameraPos;
    public Vector3 secondaryCameraPos;
    public PlayerManager cameraScript;
    public bool camShakeToggle;
    public bool mouseLock = false;
    public bool mainCameraObject = true;

    public bool multiPerspectiveState = false;

    float minX = -10, maxX = 10;
    float minY = -5, maxY = 5;
    bool useSoftBoundaries = false;
    float softness = 0.2f;


    public enum CameraStatus
    {
        FirstPerson,
        ThirdPerson,
        SideScrolling,
        TopDown
    }

    void OnGUI()
    {
        GUILayout.Label("Camera Settings", EditorStyles.boldLabel);

        GUILayout.Space(20);

        // Player Camera Script
        GUILayout.Label("Player", EditorStyles.boldLabel);
        cameraScript = (PlayerManager)EditorGUILayout.ObjectField("Player Script", cameraScript, typeof(PlayerManager), true);
        // Camera Settings
        GUILayout.Label("Camera Settings", EditorStyles.boldLabel);
        cameraObject = (Camera)EditorGUILayout.ObjectField("Camera", cameraObject, typeof(Camera), true);
        // Changing Enum Camera Perspective
        GUILayout.Label("Camera Persepective", EditorStyles.boldLabel);
        cameraStatus = (CameraStatus)EditorGUILayout.EnumPopup("Status", cameraStatus);

        GUILayout.Space(20);

        GUILayout.Label("Camera Transform", EditorStyles.boldLabel);

        // Camera Position
        Vector3 newTranPOV = EditorGUILayout.Vector3Field("Camera Position", cameraObject.transform.position);
        if (newTranPOV != cameraObject.transform.position)
        {
            Undo.RecordObject(cameraObject.transform, "Change Camera Position");
            cameraObject.transform.position = newTranPOV;
            EditorUtility.SetDirty(cameraObject.transform);

        }
        // Camera Rotation
        Vector3 newRotPOV = EditorGUILayout.Vector3Field("Camera Rotation", cameraObject.transform.eulerAngles);
        if (newRotPOV != cameraObject.transform.eulerAngles)
        {
            Undo.RecordObject(cameraObject.transform, "Change Camera Rotation");
            cameraObject.transform.eulerAngles = newRotPOV;
            EditorUtility.SetDirty(cameraObject.transform);
        }

        // FOV
        float newFov = EditorGUILayout.FloatField("Field Of View", cameraObject.fieldOfView);
        if (newFov != cameraObject.fieldOfView)
        {
            Undo.RecordObject(cameraObject, "Change Camera FOV");
            cameraObject.fieldOfView = newFov;
            EditorUtility.SetDirty(cameraObject);
        }

        // Camera Boundry
        minX = EditorGUILayout.FloatField("Min X", minX);
        maxX = EditorGUILayout.FloatField("Max X", maxX);
        minY = EditorGUILayout.FloatField("Min Y", minY);
        maxY = EditorGUILayout.FloatField("Max Y", maxY);

        useSoftBoundaries = EditorGUILayout.Toggle("Use Soft Boundaries", useSoftBoundaries);
        if (useSoftBoundaries)
            softness = EditorGUILayout.Slider("Softness", softness, 0f, 1f);


        GUILayout.Space(20);

        // --------- FIRST PERSON --------- //

        if (cameraStatus == CameraStatus.FirstPerson)
        {
            GUILayout.Label("First Person", EditorStyles.boldLabel);

            GUILayout.Space(10);

            // Camera Shake
            GUILayout.Label("Camera Shake", EditorStyles.boldLabel);
            if (cameraScript != null) 
            {
                cameraScript.camShakeToggle = EditorGUILayout.Toggle("Camera Shake Toggle", cameraScript.camShakeToggle);
                // Intensity
                cameraScript.camShakeTensity = EditorGUILayout.FloatField("Intensity", cameraScript.camShakeTensity);
                // Duration
                cameraScript.camShakeDur = EditorGUILayout.FloatField("Duration", cameraScript.camShakeDur);
                // Fade
                cameraScript.camShakeFade = EditorGUILayout.FloatField("Fade", cameraScript.camShakeFade);
                EditorUtility.SetDirty(cameraScript);

            }

            // AUTO DISABLE FEATURES
            if (cameraScript != null)
            {
                // Orthographic
                cameraObject.orthographic = EditorGUILayout.Toggle("Orthographic Toggle", cameraObject.orthographic);
                cameraObject.orthographic = false;
                // Lock Rotation
                cameraScript.camLock = EditorGUILayout.Toggle("Lock Camera Rotation", cameraScript.camLock);
                cameraScript.camLock = false;
                EditorUtility.SetDirty(cameraScript);

            }
        }

        // --------- THIRD PERSON --------- //
        else if (cameraStatus == CameraStatus.ThirdPerson)
        {           
            GUILayout.Label("Third Person", EditorStyles.boldLabel);

            GUILayout.Space(10);

            // AUTO DISABLE FEATURES
            if (cameraScript != null)
            {
                // Orthographic
                cameraObject.orthographic = EditorGUILayout.Toggle("Orthographic Toggle", cameraObject.orthographic);
                cameraObject.orthographic = false;
                // Lock Rotation
                cameraScript.camLock = EditorGUILayout.Toggle("Lock Camera Rotation", cameraScript.camLock);
                cameraScript.camLock = false;
                EditorUtility.SetDirty(cameraScript);
                // Camera Shake
                cameraScript.camShakeToggle = false;
            }
        }

        // --------- SIDE SCROLLING --------- //
        else if (cameraStatus == CameraStatus.SideScrolling)
        {
            GUILayout.Label("Side Scrolling", EditorStyles.boldLabel);

            GUILayout.Space(10);

            // Orthographic
            GUILayout.Label("Camera Projection", EditorStyles.boldLabel);
            bool isOrtho = EditorGUILayout.Toggle("Orthographic Toggle", cameraObject.orthographic);
            if (isOrtho != cameraObject.orthographic)
            {
                cameraObject.orthographic = true;
                Undo.RecordObject(cameraObject, "Projection");
                cameraObject.orthographic = isOrtho;
                EditorUtility.SetDirty(cameraObject);
            }

            // CAMERA LOCK
            if (cameraScript != null)
            {
                cameraScript.camLock = EditorGUILayout.Toggle("Lock Camera Rotation", cameraScript.camLock);
                EditorUtility.SetDirty(cameraScript);
            }

            // AUTO FEATURES
            if (cameraScript != null)
            {
                // Orthographic
                cameraObject.orthographic = true;
                // Camera Shake
                cameraScript.camShakeToggle = false;
                EditorUtility.SetDirty(cameraObject);
            }

            GUILayout.Space(10);

            // Secondary Camera
            GUILayout.Label("Secondary Camera", EditorStyles.boldLabel);
            multiPerspectiveState = EditorGUILayout.Toggle("Multi Perspective", multiPerspectiveState);
            if (multiPerspectiveState)
            {
                // Secondary Camera Object
                secondaryCameraObject = (Camera)EditorGUILayout.ObjectField("Secondary Camera Object", secondaryCameraObject, typeof(Camera), true);

                GUILayout.Space(5);

                GUILayout.Label("Secondary Camera Transform", EditorStyles.boldLabel);
                // Secondary Camera Position
                secondaryCameraPos = EditorGUILayout.Vector3Field("Secondary Camera Position", secondaryCameraPos);
                // Camera Rotation
                Vector3 newSecRotPOV = EditorGUILayout.Vector3Field("Camera Rotation", secondaryCameraObject.transform.eulerAngles);
                if (newSecRotPOV != secondaryCameraObject.transform.eulerAngles)
                {
                    Undo.RecordObject(secondaryCameraObject.transform, "Change Camera Rotation");
                    secondaryCameraObject.transform.eulerAngles = newSecRotPOV;
                    EditorUtility.SetDirty(secondaryCameraObject.transform);
                }
                // FOV
                float newSecFov = EditorGUILayout.FloatField("Field Of View", secondaryCameraObject.fieldOfView);
                if (newSecFov != secondaryCameraObject.fieldOfView)
                {
                    Undo.RecordObject(secondaryCameraObject, "Change Camera FOV");
                    secondaryCameraObject.fieldOfView = newSecFov;
                    EditorUtility.SetDirty(secondaryCameraObject);
                }
                bool isSecOrtho = EditorGUILayout.Toggle("Secondary Camera Orthographic Toggle", secondaryCameraObject.orthographic);
                if (isSecOrtho != secondaryCameraObject.orthographic)
                {
                    cameraObject.orthographic = true;
                    Undo.RecordObject(secondaryCameraObject, "Projection");
                    secondaryCameraObject.orthographic = isSecOrtho;
                    EditorUtility.SetDirty(secondaryCameraObject);
                }


                if (GUILayout.Button("Swap Camera"))
                {
                    SwapCameras();
                }
                GUILayout.Label("Currently Active: " + (cameraObject ? "Camera A" : "Camera B"));

            }
        }

        // --------- TOP DOWN --------- //
        else if (cameraStatus == CameraStatus.TopDown)
        {
            GUILayout.Label("Top Down", EditorStyles.boldLabel);

            GUILayout.Space(10);

            // Orthographic
            GUILayout.Label("Camera Projection", EditorStyles.boldLabel);
            bool isOrtho = EditorGUILayout.Toggle("Orthographic Toggle", cameraObject.orthographic);
            if (isOrtho != cameraObject.orthographic)
            {
                Undo.RecordObject(cameraObject, "Projection");
                cameraObject.orthographic = isOrtho;
                EditorUtility.SetDirty(cameraObject);
            }
            // Camera Lock
            if (cameraScript != null)
            {
                cameraScript.camLock = EditorGUILayout.Toggle("Lock Camera Rotation", cameraScript.camLock);
                EditorUtility.SetDirty(cameraScript);
            }

            // AUTO DISABLE FEATURES
            if (cameraScript != null)
            {
                // Camera Shake
                cameraScript.camShakeToggle = false;
            }


        }



        GUILayout.Space(50);
        
        if (GUILayout.Button("Close Window"))
        {
            this.Close();

        }


    }

    void SwapCameras()
    {
        if (cameraObject == null || secondaryCameraObject == null)
        {
            Debug.LogWarning("Please assign both cameras in the inspector.");
            return;
        }

        if (mainCameraObject)
        {
            cameraObject.gameObject.SetActive(false);
            secondaryCameraObject.gameObject.SetActive(true);
            cameraScript.camLock = false;
        }
        else
        {
            secondaryCameraObject.gameObject.SetActive(false);
            cameraObject.gameObject.SetActive(true);
            cameraScript.camLock = true;
        }
        mainCameraObject = !mainCameraObject;
    }



}
