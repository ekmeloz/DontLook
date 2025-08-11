using System;
using Manager;
using Models.Enums;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class FaceDirectionTracker : MonoBehaviour
{
    [SerializeField] private ARFaceManager faceManager;
    [SerializeField] private Vector2 cameraOffset = Vector2.zero;
    
    private Transform faceTransform;
    private EDirection _faceDirection; 

    private void OnFacesChanged(ARFacesChangedEventArgs eventArgs)
    {
        if (eventArgs.added.Count > 0)
        {
            faceTransform = eventArgs.added[0].transform;
        }
    }

    void Update()
    {
        if (faceTransform == null) return;

        Vector3 headRotation = faceTransform.eulerAngles;
        
        // Normalize angles to be within -180 to 180 range
        float yaw = NormalizeAngle(headRotation.y) + cameraOffset.x;   // Left/Right
        float pitch = NormalizeAngle(headRotation.x) + cameraOffset.y; // Up/Down

        var direction = pitch switch
        {
            > 20 => EDirection.Up,
            < -20 => EDirection.Down,
            _ => yaw switch
            {
                > 20 => EDirection.Right,
                < -20 => EDirection.Left,
                _ => EDirection.Forward
            }
        };

        EventManager.DelegateUserLookAt(direction);
    }

    private float NormalizeAngle(float angle)
    {
        return (angle > 180) ? angle - 360 : angle;
    }
    
    
    void OnEnable()
    {
        faceManager.facesChanged += OnFacesChanged;
    }

    private void OnDisable()
    {
        faceManager.facesChanged -= OnFacesChanged;
    }
}