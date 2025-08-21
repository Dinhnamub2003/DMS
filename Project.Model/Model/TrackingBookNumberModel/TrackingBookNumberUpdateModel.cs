using System;
using Project.Data.Enum;

namespace Project.Model.Model.TrackingBookNumberModel
{
	public class TrackingBookNumberUpdateModel
	{
		public DateTime? ExpriedDate { get; set; }
		public NumberStatus? Status { get; set; }
		public int? Number { get; set; }
		public int? UserId { get; set; }
	}
}


