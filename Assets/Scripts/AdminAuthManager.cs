using UnityEngine;
using UnityEngine.SceneManagement;
using Firebase.Auth;
using Firebase.Extensions;
using TMPro;

public class AdminAuthManager : MonoBehaviour
{
    private FirebaseAuth auth;

    [Header("Admin Configuration")]
    public string adminUID = "PASTE_YOUR_UID_FROM_FIREBASE_HERE";
    public string adminEmail = "admin@gmail.com";
    public string dashboardScene = "AdminDashboard";

    [Header("UI References")]
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;
    public TMP_Text statusText;

    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        statusText.text = "";
    }

    public void OnLoginClick()
    {
        auth.SignInWithEmailAndPasswordAsync(emailInput.text, passwordInput.text).ContinueWithOnMainThread(task => {
            if (task.IsFaulted || task.IsCanceled)
            {
                Debug.LogError("Login Failed. Check internet or credentials.");
                statusText.text = "Incorrect Email or Password.";
                statusText.color = Color.red;
                return;
            }

            if (task.Result.User.UserId == adminUID)
            {
                statusText.text = "Success! Entering...";
                statusText.color = Color.green;
                SceneManager.LoadScene(dashboardScene);
            }
            else
            {
                Debug.LogError("Unauthorized User ID.");
                auth.SignOut();
            }
        });
    }
}