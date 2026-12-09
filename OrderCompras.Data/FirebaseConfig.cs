
namespace OrdenCompras.Data;

public static class FirebaseConfig
{
    public const string ApiKey = "AIzaSyDlqNCIXuWBTfXPRouVGIYdOba8K5zsDXI";

    public const string ProjectId = "ordencomprasdb";

    public const string AuthBaseUrl =
        "https://identitytoolkit.googleapis.com/v1/";

    public const string SecureTokenUrl =
        "https://securetoken.googleapis.com/v1/";

    public const string FirestoreBaseUrl =
        "https://firestore.googleapis.com/v1/projects/";

    public static string FirestoreDocumentsUrl =>
        $"{FirestoreBaseUrl}{ProjectId}/databases/(default)/documents/";
}
