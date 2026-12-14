using UnityEngine;

// Flare's eight-frame rows use a common ground pivot. The original flying
// controller still owns movement, targeting, damage and health bars.
public sealed class WaterWyvern : MonoBehaviour
{
	public const string Id = "WyvernWater";
	internal static bool IsWyvern(string id) => id == Id || id == "MonsterAlly_" + Id;
	private static Sprite[,] frames;
	private Character actor;
	private SpriteRenderer sprite;
	private Renderer[] hidden;
	private bool preview;
	private int row;
	private AutoPaperdoll.LabeledJoint impact;
	private AutoPaperdoll.Offset originalOffset;

	private void OnDisable()
	{
		if (impact != null) impact.transformOffset = originalOffset;
		impact = null;
	}
	private float time, fireUntil;

	// Keep lane coordinates for targeting, with a shared visual pivot for the sprite and projectiles.
	public static Vector3 FlightPosition(Character unit)
	{
		var point = unit.position;
		var game = WeakGlobalMonoBehavior<InGameImpl>.Instance;
		float platform = 2.35f;
		if (game && game.villageArcher != null)
			foreach (var slot in game.villageArcher)
				if (slot) platform = Mathf.Max(platform, slot.position.y);
		point.y = Mathf.Max(point.y, platform + .25f);
		return point;
	}

	public static void Attach(Character unit, bool showcase)
	{
		var root = unit.controlledObject;
		var view = root.GetComponent<WaterWyvern>();
		if (!view) view = root.AddComponent<WaterWyvern>();
		if (frames == null || !frames[0, 0])
		{
			var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
			texture.LoadImage(Resources.Load<TextAsset>("BossRoom/WyvernWater").bytes, true);
			texture.wrapMode = TextureWrapMode.Clamp;
			frames = new Sprite[5, 8];
			for (int r = 0; r < 5; r++)
			for (int j = 0; j < 8; j++)
				frames[r, j] = Sprite.Create(texture, new Rect(j * 384, (4-r) * 336, 384, 336),
					new Vector2(168f / 384, 60f / 336), 88, 0, SpriteMeshType.FullRect);
		}
		if (!view.sprite)
		{
			view.sprite = new GameObject(Id).AddComponent<SpriteRenderer>();
			view.sprite.transform.SetParent(root.transform, false);
		}
		view.actor = unit;
		view.preview = showcase;
		view.row = 0;
		view.time = view.fireUntil = 0;
		view.hidden = root.GetComponentsInChildren<Renderer>(true);
		view.sprite.enabled = true;
		view.LateUpdate();
		if (!showcase) unit.onDeathEvent += () => PixelSpell.Starfall(unit);
	}

	public void Shoot() { fireUntil = Time.time + .28f; }

	private void LateUpdate()
	{
		if (actor == null || !sprite) return;
		foreach (var part in hidden)
			if (part && (part is MeshRenderer || part is SkinnedMeshRenderer)) part.enabled = false;
		var control = actor.controller;
		int next = preview ? 1 : actor.health <= 0 ? 4 : control.isInHurtState ? 3 :
			control.isAttacking || Time.time < fireUntil ? 2 : control.isMoving ? 1 : 0;
		if (next != row) { row = next; time = 0; }
		if (preview || row == 4 || control.impactPauseTime <= 0)
			time += Time.deltaTime * (preview || row == 4 ? 1 : control.speedModifier);
		int frame = (int)(time * (row == 4 ? 7.5f : row == 1 || row == 3 ? 15 : 10));
		sprite.sprite = frames[row, row < 2 ? frame % 8 : Mathf.Min(frame, 7)];
		sprite.flipX = !preview && control.facing == FacingType.Right;
		if (preview)
		{
			sprite.transform.localPosition = Vector3.zero;
			sprite.transform.rotation = Quaternion.Euler(0, 180, 0);
		}
		else
		{
			var game = WeakGlobalMonoBehavior<InGameImpl>.Instance;
			if (game && game.gameCamera) sprite.transform.rotation = game.gameCamera.transform.rotation;
			sprite.transform.position = FlightPosition(actor);
			// Native arrows and hit effects both follow this joint on the hidden rig.
			if (impact == null && control.autoPaperdoll)
			{
				impact = control.autoPaperdoll.GetJointData("impact_target");
				if (impact != null)
				{
					originalOffset = impact.transformOffset;
					impact.transformOffset = new AutoPaperdoll.Offset();
				}
			}
			if (impact != null && impact.joint)
				impact.transformOffset.position = Quaternion.Inverse(impact.joint.rotation) *
					(sprite.transform.position + Vector3.up * 1.25f - impact.joint.position);
		}
	}
}
