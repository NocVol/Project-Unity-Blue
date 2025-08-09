using UnityEngine;
using UnityEngine.Android;
using System.Collections.Generic;

public class PermissionManager : MonoBehaviour
{
    void Start()
    {
        RequestPermissions();
    }

    private void RequestPermissions()
    {
        string[] permissions = {
            Permission.FineLocation,
            "android.permission.BLUETOOTH",
            "android.permission.BLUETOOTH_ADMIN",
            "android.permission.BLUETOOTH_CONNECT",
            "android.permission.BLUETOOTH_SCAN",
            "android.permission.BLUETOOTH_ADVERTISE"
        };

        List<string> permissionsToRequest = new List<string>();

        foreach (string permission in permissions)
        {
            if (!Permission.HasUserAuthorizedPermission(permission))
            {
                permissionsToRequest.Add(permission);
            }
        }

        if (permissionsToRequest.Count > 0)
        {
            Permission.RequestUserPermissions(permissionsToRequest.ToArray());
        }
    }
}