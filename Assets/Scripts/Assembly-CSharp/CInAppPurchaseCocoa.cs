using System;
using System.Collections.Generic;

public class CInAppPurchaseCocoa : ICInAppPurchase
{
	private bool m_isInitialized;

	public override void Init(string[] products, string marketPublicKey)
	{
		m_isInitialized = true;
	}

	public override void Init(Dictionary<string, string> products, string marketPublicKey)
	{
		m_isInitialized = true;
	}

	public override CInAppPurchaseProduct[] GetAvailableProducts()
	{
		return null;
	}

	public override void BuyProduct(string product)
	{
	}

	public override bool IsTurnedOn()
	{
		return false;
	}

	public override bool IsAvailable()
	{
		return false;
	}

	public override string RetrieveProduct()
	{
		return null;
	}

	public override TRANSACTION_STATE GetPurchaseTransactionStatus()
	{
		return TRANSACTION_STATE.NONE;
	}

	public override void RestoreCompletedTransactions()
	{
	}

	public override RESTORE_STATE GetRestoreStatus()
	{
		return RESTORE_STATE.NONE;
	}

	public override int GetRetrievalQueueCount()
	{
		return 0;
	}

	public override string GetRetrievalQueueItem(int index)
	{
		return null;
	}

	public override void RetrievalQueueDispose(int numItems)
	{
	}
}
