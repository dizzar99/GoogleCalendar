namespace Shared.Core
{
	public class Result<TSuccess, TFailure>
	{
		private readonly TSuccess _success;
		private readonly TFailure _failure;
		private readonly bool _isSuccess;

		private Result(TSuccess success, TFailure failure, bool isSuccess)
		{
			_success = success;
			_failure = failure;
			_isSuccess = isSuccess;
		}

		public bool IsSuccess => _isSuccess;
		public bool IsFailure => !_isSuccess;

		public TSuccess Success
		{
			get
			{
				if (!IsSuccess)
				{
					throw new InvalidOperationException("Cannot access Success when the result is a failure.");
				}

				return _success;
			}
		}

		public TFailure Failure
		{
			get
			{
				if (!IsFailure)
				{
					throw new InvalidOperationException("Cannot access Failure when the result is a success.");
				}

				return _failure;
			}
		}

		public static Result<TSuccess, TFailure> SuccessResult(TSuccess success)
		{
			if (success == null)
			{
				throw new ArgumentNullException(nameof(success), "Success value cannot be null.");
			}

			return new Result<TSuccess, TFailure>(success, default!, true);
		}

		public static Result<TSuccess, TFailure> FailureResult(TFailure failure)
		{
			if (failure == null)
			{
				throw new ArgumentNullException(nameof(failure), "Failure value cannot be null.");
			}

			return new Result<TSuccess, TFailure>(default!, failure, false);
		}
	}

	public struct Unit
	{
		public static readonly Unit Value = new Unit();
	}

}
