using System.Collections.Generic;
using UnityEngine;

public class GluiAgency
{
	public enum AgentFilter
	{
		AllAgentsInAgency = 0,
		Random_OneAgentInAgency = 1
	}

	private List<GluiAgentBase> agents = new List<GluiAgentBase>();

	private GluiAgencyPersistentOrder persistentOrder;

	public List<GluiAgentBase> Agents
	{
		get
		{
			return agents;
		}
	}

	public void PersistentOrder_Set(GluiAgencyPersistentOrder persistentOrder, GameObject sender)
	{
		this.persistentOrder = persistentOrder;
		foreach (GluiAgentBase agent in agents)
		{
			persistentOrder.UpdateAgent(agent, sender);
		}
	}

	public void PersistentOrder_Clear(GameObject sender)
	{
		if (persistentOrder != null)
		{
			persistentOrder.ClearOrder(agents, sender);
			persistentOrder = null;
		}
	}

	public void Add(GluiAgentBase agent, GameObject sender)
	{
		agents.Add(agent);
		if (persistentOrder != null)
		{
			persistentOrder.UpdateAgent(agent, sender);
		}
	}

	public void Remove(GluiAgentBase agent)
	{
		agents.Remove(agent);
	}

	private static bool ContainsKey(List<AgentKey> agentKeys, string id)
	{
		if (agentKeys == null) return false;
		for (int i = 0; i < agentKeys.Count; i++)
		{
			if (agentKeys[i] != null && agentKeys[i].hash == id) return true;
		}
		return false;
	}

	public List<GluiAgentBase> Find(string agentID)
	{
		List<GluiAgentBase> list = new List<GluiAgentBase>();
		for (int i = 0; i < agents.Count; i++)
		{
			if (agents[i] != null && agentID == agents[i].ID)
			{
				list.Add(agents[i]);
			}
		}
		return list;
	}

	public List<GluiAgentBase> Find(List<AgentKey> agentKeys)
	{
		List<GluiAgentBase> list = new List<GluiAgentBase>();
		for (int i = 0; i < agents.Count; i++)
		{
			if (agents[i] != null && ContainsKey(agentKeys, agents[i].ID))
			{
				list.Add(agents[i]);
			}
		}
		return list;
	}

	public List<GluiAgentBase> Find(List<AgentKey> agentKeys, out List<GluiAgentBase> agentsNotMatching)
	{
		List<GluiAgentBase> matched = new List<GluiAgentBase>();
		List<GluiAgentBase> agentsFalse = new List<GluiAgentBase>();
		for (int i = 0; i < this.agents.Count; i++)
		{
			GluiAgentBase agent = this.agents[i];
			if (agent == null) continue;
			if (ContainsKey(agentKeys, agent.ID))
			{
				matched.Add(agent);
			}
			else
			{
				agentsFalse.Add(agent);
			}
		}
		agentsNotMatching = agentsFalse;
		return matched;
	}

	public List<GluiAgentBase> Find(List<string> agentIDList)
	{
		List<GluiAgentBase> list = new List<GluiAgentBase>();
		for (int i = 0; i < agents.Count; i++)
		{
			if (agents[i] != null && agentIDList != null && agentIDList.Contains(agents[i].ID))
			{
				list.Add(agents[i]);
			}
		}
		return list;
	}

	public List<GluiAgentBase> Find(List<string> agentIDList, out List<GluiAgentBase> agentsNotMatching)
	{
		List<GluiAgentBase> matched = new List<GluiAgentBase>();
		List<GluiAgentBase> agentsFalse = new List<GluiAgentBase>();
		for (int i = 0; i < this.agents.Count; i++)
		{
			GluiAgentBase agent = this.agents[i];
			if (agent == null) continue;
			if (agentIDList != null && agentIDList.Contains(agent.ID))
			{
				matched.Add(agent);
			}
			else
			{
				agentsFalse.Add(agent);
			}
		}
		agentsNotMatching = agentsFalse;
		return matched;
	}

	public List<GluiAgentBase> Find(AgentFilter filter)
	{
		List<GluiAgentBase> list = new List<GluiAgentBase>();
		switch (filter)
		{
		case AgentFilter.AllAgentsInAgency:
			return agents;
		case AgentFilter.Random_OneAgentInAgency:
			if (agents.Count > 0)
			{
				int index = Random.Range(0, agents.Count);
				list.Add(agents[index]);
			}
			break;
		}
		return list;
	}

	public List<GluiAgentBase> FindNot(List<GluiAgentBase> agentList)
	{
		List<GluiAgentBase> list = new List<GluiAgentBase>();
		for (int i = 0; i < agents.Count; i++)
		{
			if (agents[i] != null && (agentList == null || !agentList.Contains(agents[i])))
			{
				list.Add(agents[i]);
			}
		}
		return list;
	}
}
