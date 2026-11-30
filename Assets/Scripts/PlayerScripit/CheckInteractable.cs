using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckInteractable : MonoBehaviour
{
	private List<Interactable> _InteractableInRange = new List<Interactable>();



	

	private void OnTriggerEnter(Collider other)
	{
		if (!other.TryGetComponent(out Interactable interactable))
			return;

		_InteractableInRange.Add(interactable);
	}
	
	private void OnTriggerExit(Collider other)
	{
		if (!other.TryGetComponent(out Interactable interactable))
			return;

		_InteractableInRange.Remove(interactable);
	}
	/*
	public Interactable GetInteractable()
	{
		float minDistance = float.MaxValue;
		Interactable closestInteractable = null;
		var nullItems = new List<Interactable>();
		foreach (var  i in _InteractableInRange)
		{

			var distance = Vector3.Distance(transform.position, i.transform.position);
			if(distance < minDistance)
			{
				closestInteractable = i;
				minDistance = distance;
			}

		}
		return closestInteractable;
	}
	*/
	public Interactable GetInteractable()
	{
		float minDistance = float.MaxValue;
		Interactable closestInteractable = null;
		for (int i = 0; i < _InteractableInRange.Count; i++)
		{
			MonoBehaviour interactable = _InteractableInRange[i];
			//Clean null objects
			if (!interactable)
			{
				_InteractableInRange.RemoveAt(i);
				continue;
			}

			var distance = Vector3.Distance(transform.position, interactable.transform.position);
			if (distance < minDistance)
			{
				closestInteractable =  (Interactable)interactable;
				minDistance = distance;
			}

		}
		return closestInteractable;
	}
	
	
}
