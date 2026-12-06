using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class MultiplayerCollectionStatus
{
	private static readonly Dictionary<string, string> kAIProfileNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "EasyBalanced", "Undead Fred" },
		{ "EasyAttack", "Samurai Zack" },
		{ "EasyDefense", "Bamboo Ben" },
		{ "MediumBalanced", "Ronin Kai" },
		{ "MediumAttack", "Scarlet Riku" },
		{ "MediumDefense", "Guardian Hana" },
		{ "HardBalanced", "Crimson Kenshi" },
		{ "HardAttack", "Blade Hiro" },
		{ "HardDefense", "Fortress Taro" },
		{ "VeryHardBalanced", "Shadow Shogun" },
		{ "VeryHardAttack", "Demon Kage" },
		{ "VeryHardDefense", "Obsidian Guardian" },
		{ "MediumAbility", "Mystic Miko" },
		{ "MediumLeadership", "Captain Nobu" },
		{ "HardAbility", "Arcane Ren" },
		{ "HardLeadership", "Warlord Genji" },
		{ "VeryHardAbility", "Tempest Raijin" },
		{ "VeryHardLeadership", "Supreme Daimyo" },
		{ "EasyZombie", "Sleepy Zed" },
		{ "MediumZombie", "Gravewalker Goro" },
		{ "HardZombie", "Rotting Ronin" },
		{ "VeryHardZombie", "Undying Shogun" },
		{ "ImpossibleBalanced", "Eternal Samurai" },
		{ "ImpossibleAttack", "Bloodstorm Oni" },
		{ "ImpossibleDefense", "Immortal Bastion" },
		{ "ImpossibleAbility", "Celestial Doom" },
		{ "ImpossibleLeadership", "Emperor of War" },
		{ "ImpossibleZombie", "Deathless Daimyo" },
		{ "NightmareBalanced", "Midnight Ronin" },
		{ "NightmareAttack", "Hellblade Akuma" },
		{ "NightmareDefense", "Abyssal Fortress" },
		{ "NightmareAbility", "Void Sorcerer" },
		{ "NightmareLeadership", "Nightmare Emperor" },
		{ "NightmareZombie", "Lord of the Dead" }
	};

	private MultiplayerCollectionStatusQueryPool pool = new MultiplayerCollectionStatusQueryPool();

	private List<CollectionStatusRecord> collection = new List<CollectionStatusRecord>();

	public List<CollectionStatusRecord> Collection
	{
		get
		{
			return collection;
		}
	}

	public void Clear()
	{
		collection.Clear();
	}

	public void ClearQueryCache()
	{
		pool.Clear();
	}

	public void Add_ItemOwned(CollectionItemSchema itemData, int ownerID)
	{
		byte[] attackData = new byte[0];
		Add_ItemOwned(itemData, ownerID, attackData);
	}

	public void Add_ItemOwned(CollectionItemSchema itemData, int ownerID, byte[] attackData)
	{
		if (itemData == null)
		{
			return;
		}
		if (!Singleton<Profile>.Instance.MultiplayerData.IsLoggedIn)
		{
			Singleton<Profile>.Instance.saveData.SetValueInt("CollectionItemToAdd", itemData.CollectionID + 1);
			return;
		}
		List<CollectionStatusRecord> list = collection.FindAll((CollectionStatusRecord r) => r.CollectionID == itemData.CollectionID);
		if (Singleton<Profile>.Instance.MultiplayerData.OfflineMode)
		{
			if (list.Count > 0)
			{
				list[0].AttackData = attackData;
				list[0].AttackerID = 0;
				list[0].AIOpponent = null;
				for (int num = 1; num < list.Count; num++)
				{
					collection.Remove(list[num]);
				}
			}
			else
			{
				CollectionStatusRecord collectionStatusRecord = new CollectionStatusRecord(ownerID, itemData.CollectionID);
				collectionStatusRecord.AttackData = attackData;
				collection.Add(collectionStatusRecord);
			}
			Singleton<Profile>.Instance.saveData.SetValueInt("CollectionItemToAdd", 0);
			Singleton<Profile>.Instance.MultiplayerData.SaveOfflineCollection();
			return;
		}
		if (list.Count > 0)
		{
			if (list.Count > 1)
			{
				for (int num2 = 1; num2 < list.Count; num2++)
				{
					Remove(list[num2]);
				}
			}
			GripField[] fields = new GripField[2]
			{
				list[0].Fields[3],
				list[0].Fields[1]
			};
			list[0].AttackData = attackData;
			list[0].AttackerID = 0;
			list[0].AIOpponent = null;
			GripNetwork.UpdateRecord("PlayerCollection", list[0].RecordID, fields, delegate
			{
			});
			return;
		}
		CollectionStatusRecord newRecord = new CollectionStatusRecord(ownerID, itemData.CollectionID);
		newRecord.AttackData = attackData;
		collection.Add(newRecord);
		GripNetwork.CreateRecord("PlayerCollection", newRecord.Fields, (GripNetwork.Result result, int recordID) =>
		{
			if (result == GripNetwork.Result.Success)
			{
				newRecord.RecordID = recordID;
				Singleton<Profile>.Instance.saveData.SetValueInt("CollectionItemToAdd", 0);
			}
			else
			{
				Singleton<Profile>.Instance.saveData.SetValueInt("CollectionItemToAdd", itemData.CollectionID + 1);
				Singleton<Profile>.Instance.MultiplayerData.Logout();
			}
		});
	}

	public void Add(CollectionStatusRecord record)
	{
		collection.Add(record);
	}

	public void RemoveAll()
	{
		if (Singleton<Profile>.Instance.MultiplayerData.OfflineMode)
		{
			collection.Clear();
			Singleton<Profile>.Instance.MultiplayerData.SaveOfflineCollection();
			return;
		}
		collection.ForEach((CollectionStatusRecord record) =>
		{
			GripNetwork.RemoveRecord("PlayerCollection", record.RecordID, delegate
			{
			});
		});
		collection.Clear();
	}

	public void RemoveRandom(int count)
	{
		while (count > 0 && collection.Count > 0)
		{
			count--;
			CollectionStatusRecord record = collection[UnityEngine.Random.Range(0, collection.Count)];
			Remove(record);
		}
	}

	public void Remove(CollectionItemSchema itemData)
	{
		List<CollectionStatusRecord> list = collection.FindAll((CollectionStatusRecord r) => r.CollectionID == itemData.CollectionID);
		foreach (CollectionStatusRecord item in list)
		{
			Remove(item);
		}
	}

	public bool Remove(CollectionStatusRecord record)
	{
		if (!Singleton<Profile>.Instance.MultiplayerData.IsLoggedIn)
		{
			return false;
		}
		if (record == null)
		{
			return false;
		}
		if (!collection.Remove(record))
		{
		}
		if (Singleton<Profile>.Instance.MultiplayerData.OfflineMode)
		{
			Singleton<Profile>.Instance.MultiplayerData.SaveOfflineCollection();
			return true;
		}
		if (record.RecordID != 0)
		{
			Singleton<Profile>.Instance.FlurrySession.CollectiblesForfeited++;
			GripNetwork.RemoveRecord("PlayerCollection", record.RecordID, delegate
			{
				GluiActionSender.SendGluiAction("QUERY_HAS_COLLECTIBLE_CONFLICT", null, null);
			});
		}
		return true;
	}

	public static int GetDefenseTimeLimit()
	{
		if (Profile.FastLoseItem)
		{
			return 120;
		}
		return (int)Singleton<Profile>.Instance.GetCurrentUpgradeAmount("DefenseTimer");
	}

	public void CheckForUndefendedItems()
	{
		int defensePeriodSeconds = GetDefenseTimeLimit();
		DateTime markedTime = new DateTime(2000, 1, 1);
		List<CollectionStatusRecord> list = collection.FindAll((CollectionStatusRecord record) =>
		{
			int num;
			if (record.AttackerID.HasValue)
			{
				int? attackerID = record.AttackerID;
				if ((attackerID.GetValueOrDefault() != 0 || !attackerID.HasValue) && record.AttackTime.Value.AddSeconds(defensePeriodSeconds).CompareTo(SntpTime.UniversalTime) <= 0)
				{
					DateTime? attackTime = record.AttackTime;
					num = ((attackTime.GetValueOrDefault() != markedTime || !attackTime.HasValue) ? 1 : 0);
					goto IL_00a3;
				}
			}
			num = 0;
			goto IL_00a3;
			IL_00a3:
			return (byte)num != 0;
		});
		list.ForEach((CollectionStatusRecord record) =>
		{
			record.AttackTime = markedTime;
			if (!Singleton<Profile>.Instance.MultiplayerData.OfflineMode)
			{
				GripField[] fields = new GripField[1] { record.Fields[2] };
				GripNetwork.UpdateRecord("PlayerCollection", record.RecordID, fields, (GripNetwork.Result result) =>
				{
					if (result == GripNetwork.Result.Success)
					{
						Singleton<Profile>.Instance.collectionItemLossRating += 20;
					}
				});
			}
		});
		if (Singleton<Profile>.Instance.MultiplayerData.OfflineMode && list.Count > 0)
		{
			Singleton<Profile>.Instance.collectionItemLossRating += 20 * list.Count;
			Singleton<Profile>.Instance.MultiplayerData.SaveOfflineCollection();
		}
	}

	public int GetShortestDefenseDuration()
	{
		List<CollectionStatusRecord> list = collection.FindAll((CollectionStatusRecord record) =>
		{
			int num3;
			if (record.AttackerID.HasValue)
			{
				int? attackerID = record.AttackerID;
				num3 = ((attackerID.GetValueOrDefault() != 0 || !attackerID.HasValue) ? 1 : 0);
			}
			else
			{
				num3 = 0;
			}
			return (byte)num3 != 0;
		});
		int num = -1;
		int defenseTimeLimit = GetDefenseTimeLimit();
		foreach (CollectionStatusRecord item in list)
		{
			int num2 = (int)(item.AttackTime.Value.AddSeconds(defenseTimeLimit) - SntpTime.UniversalTime).TotalSeconds;
			if (num2 > 0 && (num2 < num || num < 0))
			{
				num = num2;
			}
		}
		return num;
	}

	public void Clamp_AttackedItemTimes()
	{
		bool flag = false;
		collection.ForEach((CollectionStatusRecord record) =>
		{
			if (record.AttackTime.HasValue)
			{
				DateTime? attackTime = record.AttackTime;
				if (attackTime.HasValue && attackTime.Value > SntpTime.UniversalTime)
				{
					record.AttackTime = SntpTime.UniversalTime;
					flag = true;
					if (!Singleton<Profile>.Instance.MultiplayerData.OfflineMode)
					{
						GripField[] fields = new GripField[1] { record.Fields[2] };
						GripNetwork.UpdateRecord("PlayerCollection", record.RecordID, fields, delegate
						{
						});
					}
				}
			}
		});
		if (flag && Singleton<Profile>.Instance.MultiplayerData.OfflineMode)
		{
			Singleton<Profile>.Instance.MultiplayerData.SaveOfflineCollection();
		}
	}

	public MultiplayerCollectionStatusQueryResponse Find(int collectionID)
	{
		MultiplayerCollectionStatusQueryResponse multiplayerCollectionStatusQueryResponse = new MultiplayerCollectionStatusQueryResponse("FIND_USER_RECORDS", collectionID);
		multiplayerCollectionStatusQueryResponse.records = collection.FindAll((CollectionStatusRecord record) => record.CollectionID == collectionID);
		return multiplayerCollectionStatusQueryResponse;
	}

	public CollectionStatusRecord FindItem(int collectionID)
	{
		return collection.Find((CollectionStatusRecord record) => record.CollectionID == collectionID);
	}

	public MultiplayerCollectionStatusQueryResponse.MultiplayerCollectionStatusAggregate FindFirstConflict()
	{
		bool isNewQuery;
		MultiplayerCollectionStatusQueryResponse multiplayerCollectionStatusQueryResponse = pool.Query("FIND_FIRST_CONFLICT", 0, out isNewQuery);
		if (isNewQuery)
		{
			multiplayerCollectionStatusQueryResponse.records = collection;
		}
		MultiplayerCollectionStatusQueryResponse.MultiplayerCollectionStatusAggregate aggregate;
		multiplayerCollectionStatusQueryResponse.Aggregate(Singleton<Profile>.Instance.MultiplayerData.OwnerID, out aggregate);
		return aggregate;
	}

	public void FindPotentialChallenges(int collectionID, int AIOpponentsToAdd, Action<MultiplayerCollectionStatusQueryResponse> onComplete)
	{
		if (onComplete == null)
		{
			return;
		}
		if (Singleton<Profile>.Instance.MultiplayerData.OfflineMode)
		{
			MultiplayerCollectionStatusQueryResponse multiplayerCollectionStatusQueryResponse = new MultiplayerCollectionStatusQueryResponse("FIND_OFFLINE_AI_CHALLENGES", collectionID);
			multiplayerCollectionStatusQueryResponse.records = new List<CollectionStatusRecord>();
			multiplayerCollectionStatusQueryResponse.friendRecords = new List<CollectionStatusRecord>();
			multiplayerCollectionStatusQueryResponse.nonFriendRecords = new List<CollectionStatusRecord>();
			AddAIOpponents(multiplayerCollectionStatusQueryResponse, AIEnemySchema.Count("CollectionEnemies"));
			multiplayerCollectionStatusQueryResponse.SortRecords();
			onComplete(multiplayerCollectionStatusQueryResponse);
			return;
		}
		if (!Singleton<Profile>.Instance.MultiplayerData.IsLoggedIn)
		{
			onComplete(null);
			return;
		}
		bool isNewQuery;
		MultiplayerCollectionStatusQueryResponse response = pool.Query("FIND_POTENTIAL_CHALLENGES", collectionID, out isNewQuery);
		if (isNewQuery)
		{
			response.records = new List<CollectionStatusRecord>();
			response.friendRecords = new List<CollectionStatusRecord>();
			response.nonFriendRecords = new List<CollectionStatusRecord>();
			DateTime currentTime = SntpTime.UniversalTime;
			string sqlFilter = string.Format("collectionID={0} AND version={1} AND attackerID={2}", collectionID, CollectionStatusRecord.kCollectionVersion, 0);
			CollectionItemSchema selectedCard = MultiplayerGlobalHelpers.GetSelectedCard();
			int num = ((selectedCard != null) ? selectedCard.soulsToAttack : 0);
			int num2 = 3;
			while (num2 > 0 && Singleton<Profile>.Instance.souls < num + MultiplayerData.AmuletExtraCost(num2))
			{
				num2--;
			}
			if (num2 < 3)
			{
				sqlFilter += string.Format(" AND defenseBuff2<={0}", num2);
			}
			string nonFriendQuery = sqlFilter;
			int myDefense = Singleton<Profile>.Instance.MaxDefensiveRating;
			int num3 = myDefense * 2;
			int num4 = myDefense / 2;
			nonFriendQuery += string.Format(" AND attackRating > {0} AND attackRating < {1}", num4, num3);
			if (Integrity.IsJailbroken())
			{
				nonFriendQuery += " AND JailBroken = 1";
			}
			GripNetwork.CountRecords("PlayerCollection", nonFriendQuery, (GripNetwork.Result countResult, int count) =>
			{
				if (countResult == GripNetwork.Result.Success)
				{
					bool friendQueryComplete = false;
					bool nonFriendQueryComplete = false;
					bool completionSent = false;
					Action completeWhenQueriesFinish = () =>
					{
						if (!completionSent && friendQueryComplete && nonFriendQueryComplete)
						{
							completionSent = true;
							response.SortRecords();
							onComplete(response);
						}
					};
					Action<int> action = (int recordCount) =>
					{
						int num6 = recordCount * 2;
						int num7 = count / num6;
						if (num7 > 0 && count % num6 < 10)
						{
							num7--;
						}
						int pageNumber = UnityEngine.Random.Range(0, num7);
						GripNetwork.SearchRecords("PlayerCollection", Singleton<Profile>.Instance.MultiplayerData.kPlayerCollectionFields, nonFriendQuery, null, null, num6, pageNumber, (GripNetwork.Result result, GripField[,] fields) =>
						{
							List<CollectionStatusRecord> list = new List<CollectionStatusRecord>();
							if (fields != null)
							{
								for (int i = 0; i < fields.GetLength(0); i++)
								{
									CollectionStatusRecord collectionStatusRecord = CollectionStatusRecord.FromFields(fields, i);
									if (collectionStatusRecord.OwnerID != Singleton<Profile>.Instance.MultiplayerData.OwnerID)
									{
										int? attackerID = collectionStatusRecord.AttackerID;
										if (attackerID.GetValueOrDefault() == 0 && attackerID.HasValue && (currentTime - collectionStatusRecord.ShieldTime).TotalSeconds > 0.0)
										{
											list.Add(collectionStatusRecord);
										}
									}
								}
							}
							if (list.Count > 0)
							{
								list.Sort(new MultiplayerCollectionStatusQueryResponse.RelativeAttackRatingComparer());
								int num8 = 0;
								foreach (CollectionStatusRecord item in list)
								{
									if (item.AttackRating > myDefense)
									{
										break;
									}
									num8++;
								}
								int num9 = list.Count - num8;
								if (num8 > 0)
								{
									int num10 = Mathf.Max(1, recordCount - num9);
									int num11 = num8 - 1;
									while (num10 > 0 && num11 > 0)
									{
										CollectionStatusRecord collectionStatusRecord2 = list[num11];
										bool flag = false;
										foreach (CollectionStatusRecord record in response.records)
										{
											if (record.OwnerID == collectionStatusRecord2.OwnerID)
											{
												flag = true;
												break;
											}
										}
										if (!flag)
										{
											response.records.Insert(0, collectionStatusRecord2);
											collectionStatusRecord2.CalculateSoulCost();
											response.nonFriendRecords.Add(collectionStatusRecord2);
											num10--;
										}
										num11--;
									}
								}
								int count2 = response.nonFriendRecords.Count;
								for (int j = num8; j < list.Count; j++)
								{
									CollectionStatusRecord collectionStatusRecord3 = list[j];
									bool flag2 = false;
									foreach (CollectionStatusRecord record2 in response.records)
									{
										if (record2.OwnerID == collectionStatusRecord3.OwnerID)
										{
											flag2 = true;
											break;
										}
									}
									if (!flag2)
									{
										response.records.Add(collectionStatusRecord3);
										collectionStatusRecord3.CalculateSoulCost();
										response.nonFriendRecords.Add(collectionStatusRecord3);
									}
								}
								int num12 = response.nonFriendRecords.Count - recordCount;
								num9 = Mathf.Max(1, response.nonFriendRecords.Count - count2);
								int num13 = Mathf.Max(2, num9 / (num12 + 1));
								int num14 = count2;
								for (int k = 0; k < num12; k++)
								{
									num14 += num13;
									if (num14 < response.nonFriendRecords.Count - 1 && num14 > 0)
									{
										response.nonFriendRecords.RemoveAt(num14);
										num14--;
									}
								}
							}
							response.DeduplicateRecords();
							AIOpponentsToAdd = Mathf.Min(AIOpponentsToAdd, 30 - response.records.Count);
							if (AIOpponentsToAdd > 0)
							{
								AddAIOpponents(response, AIOpponentsToAdd);
							}
							nonFriendQueryComplete = true;
							completeWhenQueriesFinish();
						});
					};
					if (Singleton<Profile>.Instance.MultiplayerData.Friends != null && Singleton<Profile>.Instance.MultiplayerData.Friends.Count > 0)
					{
						string text = sqlFilter + " AND ownerid IN (";
						int num5 = 0;
						foreach (MultiplayerData.FriendData friend in Singleton<Profile>.Instance.MultiplayerData.Friends)
						{
							if (num5 > 0)
							{
								text += ", ";
							}
							text = text + "'" + friend.gamespyID + "'";
							num5++;
						}
						text += ")";
						int a = 30;
						GripNetwork.SearchRecords("PlayerCollection", Singleton<Profile>.Instance.MultiplayerData.kPlayerCollectionFields, text, null, null, num5, 1, (GripNetwork.Result result, GripField[,] fields) =>
						{
							if (fields != null)
							{
								for (int i = 0; i < fields.GetLength(0); i++)
								{
									CollectionStatusRecord collectionStatusRecord = CollectionStatusRecord.FromFields(fields, i);
									if (collectionStatusRecord.OwnerID != Singleton<Profile>.Instance.MultiplayerData.OwnerID)
									{
										int? attackerID = collectionStatusRecord.AttackerID;
										if (attackerID.GetValueOrDefault() == 0 && attackerID.HasValue && (currentTime - collectionStatusRecord.ShieldTime).TotalSeconds > 0.0)
										{
											collectionStatusRecord.SoulCostToAttack = Singleton<Profile>.Instance.MultiplayerData.MultiplayerGameSessionData.collectionItem_InConflict.soulsToAttack;
											response.records.Add(collectionStatusRecord);
											response.friendRecords.Add(collectionStatusRecord);
										}
									}
								}
							}
							friendQueryComplete = true;
							completeWhenQueriesFinish();
						});
						a = Mathf.Max(a, 15);
						action(a);
					}
					else
					{
						friendQueryComplete = true;
						action(30);
					}
				}
				else
				{
					AddAIOpponents(response, AIOpponentsToAdd);
					onComplete(response);
				}
			});
		}
		else
		{
			onComplete(response);
		}
	}

	public void TestAttackAll()
	{
		collection.ForEach((CollectionStatusRecord record) =>
		{
			if (record.OwnerID == Singleton<Profile>.Instance.MultiplayerData.OwnerID)
			{
				Singleton<Profile>.Instance.MultiplayerData.ReportChallengeSuccess(record);
			}
		});
	}

	public void TestDefendAll()
	{
		collection.ForEach((CollectionStatusRecord record) =>
		{
			if (record.AttackerID.HasValue)
			{
				Singleton<Profile>.Instance.MultiplayerData.ReportDefenseSuccess(record);
			}
		});
	}

	public List<int> GetRandomSet(int count, int maxValue)
	{
		List<int> list = new List<int>();
		count = Mathf.Clamp(count, 0, maxValue);
		for (int i = 0; i < count; i++)
		{
			int item;
			do
			{
				item = UnityEngine.Random.Range(0, maxValue);
			}
			while (list.Contains(item));
			list.Add(item);
		}
		return list;
	}

	public void AddAIOpponents(MultiplayerCollectionStatusQueryResponse response, int countToAdd)
	{
		int maxValue = AIEnemySchema.Count("CollectionEnemies");
		List<int> randomSet = GetRandomSet(countToAdd, maxValue);
		randomSet.ForEach((int value) =>
		{
			string tableRecordKey = AIEnemySchema.FromIndex("CollectionEnemies", value);
			AIEnemySchema record = AIEnemySchema.GetRecord(tableRecordKey);
			if (record != null)
			{
				string text = BuildAIProfileName(DataBundleRuntime.RecordKey(tableRecordKey));
				CollectionStatusRecord collectionStatusRecord = new CollectionStatusRecord(0, 0)
				{
					AttackerID = value,
					SoulCostToAttack = Singleton<Profile>.Instance.MultiplayerData.MultiplayerGameSessionData.collectionItem_InConflict.soulsToAttack
				};
				collectionStatusRecord.AIOpponent.userName = text;
				collectionStatusRecord.AIOpponent.loadout.UpdateFromAISchema(record);
				collectionStatusRecord.AIOpponent.loadout.playerName = text;
				collectionStatusRecord.AIOpponent.attackRating = collectionStatusRecord.AIOpponent.loadout.defenseRating;
				collectionStatusRecord.UserName = text;
				collectionStatusRecord.AttackRating = collectionStatusRecord.AIOpponent.attackRating;
				int aIDefensiveBuffMaxLevel = GetAIDefensiveBuffMaxLevel(record);
				int num = UnityEngine.Random.Range(0, aIDefensiveBuffMaxLevel + 1);
				int num2 = UnityEngine.Random.Range(0, aIDefensiveBuffMaxLevel + 1);
				collectionStatusRecord.DefenseBuff1 = num;
				collectionStatusRecord.DefenseBuff2 = num2;
				collectionStatusRecord.AIOpponent.defensiveBuff1 = num;
				collectionStatusRecord.AIOpponent.defensiveBuff2 = num2;
				collectionStatusRecord.CalculateSoulCost();
				response.records.Add(collectionStatusRecord);
				response.nonFriendRecords.Add(collectionStatusRecord);
			}
		});
	}

	public static bool InitializeAIOpponent(CollectionStatusRecord collectionStatusRecord, int aiProfileIndex, byte[] packedLoadout)
	{
		if (collectionStatusRecord == null)
		{
			return false;
		}
		int num = AIEnemySchema.Count("CollectionEnemies");
		if (aiProfileIndex < 0 || aiProfileIndex >= num)
		{
			return false;
		}
		string tableRecordKey = AIEnemySchema.FromIndex("CollectionEnemies", aiProfileIndex);
		AIEnemySchema record = AIEnemySchema.GetRecord(tableRecordKey);
		if (record == null)
		{
			return false;
		}
		string text = BuildAIProfileName(DataBundleRuntime.RecordKey(tableRecordKey));
		MultiplayerProfileLoadout multiplayerProfileLoadout;
		if (packedLoadout != null && packedLoadout.Length > 0)
		{
			multiplayerProfileLoadout = new MultiplayerProfileLoadout(packedLoadout);
		}
		else
		{
			multiplayerProfileLoadout = new MultiplayerProfileLoadout();
			multiplayerProfileLoadout.UpdateFromAISchema(record);
		}
		multiplayerProfileLoadout.playerName = text;
		collectionStatusRecord.AIOpponent = new MultiplayerData.MultiplayerUserDataQueryResponse
		{
			userID = 0,
			userName = text,
			loadout = multiplayerProfileLoadout,
			attackRating = multiplayerProfileLoadout.defenseRating
		};
		return true;
	}

	private static int GetAIDefensiveBuffMaxLevel(AIEnemySchema aiSchema)
	{
		if (aiSchema != null && !string.IsNullOrEmpty(aiSchema.id))
		{
			if (aiSchema.id.StartsWith("Easy", StringComparison.OrdinalIgnoreCase))
			{
				return 1;
			}
			if (aiSchema.id.StartsWith("Medium", StringComparison.OrdinalIgnoreCase))
			{
				return 2;
			}
			if (string.Equals(aiSchema.id, "HeroZombie", StringComparison.OrdinalIgnoreCase) && aiSchema.heroLevel <= 2)
			{
				return 2;
			}
		}
		return 3;
	}

	private static string BuildAIProfileName(string recordKey)
	{
		string value;
		if (!string.IsNullOrEmpty(recordKey) && kAIProfileNames.TryGetValue(recordKey, out value))
		{
			return value;
		}
		int num = MultiplayerAIOpponentSchema.Count("MultiplayerAIOpponentData");
		if (num > 0)
		{
			int num2 = UnityEngine.Random.Range(0, num);
			for (int i = 0; i < num; i++)
			{
				string tableRecordKey = MultiplayerAIOpponentSchema.FromIndex("MultiplayerAIOpponentData", (num2 + i) % num);
				MultiplayerAIOpponentSchema record = MultiplayerAIOpponentSchema.GetRecord(tableRecordKey);
				if (record != null && !DataBundleRecordKey.IsNullOrEmpty(record.displayName))
				{
					string stringFromStringRef = StringUtils.GetStringFromStringRef(record.displayName);
					if (!string.IsNullOrEmpty(stringFromStringRef))
					{
						return stringFromStringRef;
					}
				}
			}
		}
		if (string.IsNullOrEmpty(recordKey))
		{
			return "Offline Bot";
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int j = 0; j < recordKey.Length; j++)
		{
			char c = recordKey[j];
			if (j > 0 && char.IsUpper(c) && !char.IsUpper(recordKey[j - 1]))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}
}
