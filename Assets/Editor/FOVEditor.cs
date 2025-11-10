using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(FOV))]
public class FOVEditor : Editor
{
    private void OnSceneGUI()
    {
        FOV fov = (FOV)target;

        Handles.color = Color.white;
        float rad = (-fov.angle / 2 + fov.transform.eulerAngles.z) * Mathf.Deg2Rad;
        Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0);
        Vector2 center = new Vector2(fov.transform.position.x, fov.transform.position.y + 0.01f);
        Handles.DrawWireArc(center, Vector3.forward, dir,  360, fov.radius);

        Vector3 leftAngle = DirectionFromAngle(fov.transform.eulerAngles.y, -fov.angle / 2);
        Vector3 rightAngle = DirectionFromAngle(fov.transform.eulerAngles.y, fov.angle / 2);

        Handles.color = Color.blue;
        Handles.DrawLine(fov.transform.position, fov.transform.position + leftAngle * fov.radius);
        Handles.DrawLine(fov.transform.position, fov.transform.position + rightAngle * fov.radius);

        if (fov.canSeeTarget)
        {
            Handles.color = Color.green;
            Handles.DrawLine(fov.transform.position, fov.target.transform.position);
        }
    }

    private Vector3 DirectionFromAngle(float eulerY, float angleInDegress)
    {
        angleInDegress += eulerY;

        return new Vector3(Mathf.Sin(angleInDegress * Mathf.Deg2Rad), Mathf.Cos(angleInDegress * Mathf.Deg2Rad), 0);
    }
}