using System;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
	public Team team;

	public Animator anim;

	public Board board;

	public Transform axis;

	public Dictionary<EffectType, BaseEffect> effects;

	[NonSerialized]
	public List<SpriteRenderer> spriteRenderers;

	protected virtual void Awake()
	{
	}

	public void SetPosition(Vector3 targetPosition)
	{
	}

	protected virtual void GetSpriteRenderers()
	{
	}

	public bool TryGetEffect<T>(EffectType effectType, out T targetEffect) where T : BaseEffect
	{
		targetEffect = null;
		return false;
	}
}
