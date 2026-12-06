using System;
using UnityEngine;

public static class HeroProjectileCollectionGlow
{
	private const string kWeaponsCollectionsGlowPrefabPath = "Assets/Game/Resources/FX/WeaponsCollectionsGlow.prefab";

	private const string kWeaponsCollectionsGlowName = "WeaponsCollectionsGlow";

	public static void Attach(GameObject projectileObject, string characterId, int ownerId)
	{
		if (projectileObject == null)
		{
			return;
		}
		if (!ShouldShow(characterId, ownerId))
		{
			Release(projectileObject);
			return;
		}
		GameObject gameObject = FindAttachedGlow(projectileObject);
		if (gameObject == null)
		{
			SharedResourceLoader.SharedResource cachedResource = ResourceCache.GetCachedResource("Assets/Game/Resources/FX/WeaponsCollectionsGlow.prefab", 1);
			if (cachedResource == null || !(cachedResource.Resource is GameObject))
			{
				return;
			}
			gameObject = GameObjectPool.DefaultObjectPool.Acquire(cachedResource.Resource as GameObject);
			if (gameObject == null)
			{
				return;
			}
		}
		gameObject.transform.parent = projectileObject.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		gameObject.SetActive(true);
		MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>(true);
		MeshRenderer[] array = componentsInChildren;
		foreach (MeshRenderer meshRenderer in array)
		{
			meshRenderer.enabled = true;
		}
		ParticleEmitter[] componentsInChildren2 = gameObject.GetComponentsInChildren<ParticleEmitter>(true);
		ParticleEmitter[] array2 = componentsInChildren2;
		foreach (ParticleEmitter particleEmitter in array2)
		{
			particleEmitter.emit = true;
		}
		ParticleSystem[] componentsInChildren3 = gameObject.GetComponentsInChildren<ParticleSystem>(true);
		ParticleSystem[] array3 = componentsInChildren3;
		foreach (ParticleSystem particleSystem in array3)
		{
			particleSystem.Play();
		}
	}

	public static void Release(GameObject projectileObject)
	{
		GameObject gameObject = FindAttachedGlow(projectileObject);
		if (!(gameObject == null))
		{
			gameObject.transform.parent = null;
			GameObjectPool.DefaultObjectPool.Release(gameObject);
		}
	}

	private static GameObject FindAttachedGlow(GameObject projectileObject)
	{
		if (projectileObject == null)
		{
			return null;
		}
		Transform transform = projectileObject.transform.Find("WeaponsCollectionsGlow");
		return (transform != null) ? transform.gameObject : null;
	}

	private static bool ShouldShow(string characterId, int ownerId)
	{
		if (!IsProjectileGlowHero(characterId))
		{
			return false;
		}
		return GetBowCollectionCount(ownerId) > 0;
	}

	private static bool IsProjectileGlowHero(string characterId)
	{
		if (string.IsNullOrEmpty(characterId) || !Singleton<HeroesDatabase>.Exists)
		{
			return false;
		}
		string id = NormalizeHeroId(characterId);
		return Singleton<HeroesDatabase>.Instance.ResolveSchemaForLoadout(id) != null;
	}

	private static string NormalizeHeroId(string characterId)
	{
		if (string.Equals(characterId, "HeroAbilities", StringComparison.OrdinalIgnoreCase))
		{
			return "HeroAbility";
		}
		return characterId;
	}

	private static int GetBowCollectionCount(int ownerId)
	{
		if (!Singleton<Profile>.Exists)
		{
			return 0;
		}
		if (ownerId != 0)
		{
			MultiplayerData.MultiplayerUserDataQueryResponse currentOpponent = Singleton<Profile>.Instance.MultiplayerData.CurrentOpponent;
			return (currentOpponent != null && currentOpponent.loadout != null) ? currentOpponent.loadout.bowsCollected : 0;
		}
		return Mathf.Max(Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("Bow"), Singleton<Profile>.Instance.MultiplayerData.CollectionLevel("bow"));
	}
}
