using Authorization.Application.Services.Cache;
using Microsoft.AspNetCore.DataProtection;
using System.Text.Json;

namespace Authorization.Application.Services.CSRFToken
{
	public class CSRFTokenService : ICSRFTokenService
	{
		private const string DataProtectionPurpose = "CsrfTokenPurpose";
		private readonly ICache _cache;
		private readonly IDataProtector _dataProtector;

		public CSRFTokenService(IDataProtectionProvider dataProtectionProvider, ICache cache)
		{
			_dataProtector = dataProtectionProvider.CreateProtector(DataProtectionPurpose);
			_cache = cache;
		}
		public string GenerateToken(string userId)
		{
			var csrfToken = Guid.NewGuid().ToString();

			var model = new CSRFTokenModel
			{
				Token = csrfToken,
				UserId = userId
			};

			var serializedModel = JsonSerializer.Serialize(model);
			var encryptedModel = _dataProtector.Protect(serializedModel);

			_cache.Set(csrfToken, encryptedModel, TimeSpan.FromMinutes(1));

			return encryptedModel;
		}

		public bool TryValidateToken(string receivedToken, out string userId)
		{
			userId = string.Empty;

			try
			{
				var decryptedModel = _dataProtector.Unprotect(receivedToken);
				var model = JsonSerializer.Deserialize<CSRFTokenModel>(decryptedModel);

				if (string.IsNullOrEmpty(model?.Token))
					return false;

				var cachedValue = _cache.Get<string>(model.Token);
				if (cachedValue != null && cachedValue == receivedToken)
				{
					_cache.Remove(model.Token);
					userId = model.UserId;
					return true;
				}

				return false;
			}
			catch
			{
				return false;
			}
		}
	}
}
