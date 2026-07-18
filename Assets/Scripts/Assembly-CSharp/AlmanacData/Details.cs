using System;
using System.Collections.Generic;

namespace AlmanacData
{
	[Serializable]
	public class Details
	{
		public string type;

		public string title;

		public string text;

		public List<Link> link;
	}
}
