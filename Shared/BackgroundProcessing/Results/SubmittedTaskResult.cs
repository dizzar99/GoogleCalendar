using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.BackgroundProcessing.Results
{
	public class SubmittedTaskResult : TaskResult
	{
		public SubmittedTaskResult(Guid guid) : base(guid)
		{
			Status = TaskStatus.Submitted;
		}
	}
}
