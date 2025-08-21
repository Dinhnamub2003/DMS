using System;
using Project.Data.Enum;

namespace Project.Model.Model.TrackingBookNumberModel
{
	public class TrackingBookNumberViewModel
	{
		public int Id { get; set; }
		public int TrackingBookId { get; set; }
		public DateTime ExpriedDate { get; set; }
		public NumberStatus? Status { get; set; }
		public int Number { get; set; }
		public int UserId { get; set; }
	}
}


