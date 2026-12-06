using UnityEngine;

public class ProjectileAttachmentMarker : MonoBehaviour
{
	public static void Mark(GameObject projectileObject)
	{
		if (projectileObject != null && projectileObject.GetComponent<ProjectileAttachmentMarker>() == null)
		{
			projectileObject.AddComponent<ProjectileAttachmentMarker>();
		}
	}
}
