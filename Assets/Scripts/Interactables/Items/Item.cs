using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

//namespace Assets.Scripts.Interactables.Items
//{
	class Item : Interactable
	{
		[SerializeField] private ItemData itemData;
		public ItemData ItemData => itemData;
		public string ItemName => itemData.ItemName;
        public int MaxStackAmount => itemData.MaxStackAmount;
    public override void Interact()
    {
        var anim = GameObject.FindWithTag("Player").GetComponent<Animator>();
        var playerInventory = PlayerInventory.Instance;

        anim.SetTrigger("TakeItem");
        playerInventory.AddItem(itemData);
        //gameObject.SetActive(false);
        Destroy(gameObject);
        //StartCoroutine(DestroyObj());
    }
    public IEnumerator DestroyObj()
    {

        yield return new WaitForSeconds(1);
        Destroy(gameObject);
        Debug.Log("Distrutto");


    } 
}

