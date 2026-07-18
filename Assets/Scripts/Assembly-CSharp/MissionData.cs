using System;
using System.Collections.Generic;

[Serializable]
public class MissionData
{
	public AdvantureLevel level;

	public MissionResult result;

	public List<MissionResult> unlockedResult;
}
