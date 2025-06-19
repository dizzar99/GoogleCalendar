using CalendarEventCreator.Client.Application.ExternalServiceInterfaces;
using CalendarEventCreator.Client.Domain.Services;
using CalendarEventCreator.Client.Telegram.Handlers.Abstractions;
using CalendarEventCreator.Client.Telegram.Services;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Handlers.Commands
{
	public class StartCommandHandler : BaseBotCommandHandler
	{
		private readonly IAuthorizationClient _authorizationClient;
		private readonly ITelegramMessageSender _sender;

		public StartCommandHandler(IAuthorizationClient authClient, ITelegramMessageSender sender, IStore<long, UserState> state) : base(state) 
		{ 
			_authorizationClient = authClient;
			_sender = sender;
		}

		protected override string Command => "start";

		protected override async Task HandleInternalAsync(Update update)
		{
			var authUrl = await _authorizationClient.GetAuthenticationUrl(update.Message.Chat.Id.ToString());

			var message = Messages.Authenticate(authUrl);
			await _sender.SendAsync(update.Message.Chat.Id, message);
		}
	}
}
