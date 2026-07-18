using System;
using System.Collections.Generic;

[Serializable]
public class PetData
{
	public PetType petType;

	public int attributeCount;

	public List<PetBuff> petBuffs;

	public MiniPet LoadPet(Board board, PetType petType)
	{
		return null;
	}
}
