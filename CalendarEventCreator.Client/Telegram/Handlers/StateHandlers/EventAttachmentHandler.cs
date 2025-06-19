using CalendarEventCreator.Client.Application.UseCases;
using CalendarEventCreator.Client.Domain.Entities;
using CalendarEventCreator.Client.Domain.Services;
using CalendarEventCreator.Client.Telegram.Handlers.Abstractions;
using CalendarEventCreator.Client.Telegram.Services;
using Telegram.Bot.Types;

namespace CalendarEventCreator.Client.Telegram.Handlers.StateHandlers
{
	public class EventAttachmentHandler : BaseBotStateHandler
	{
		private readonly IStore<long, CalendarEventBuilder> _eventStore;
		private readonly UploadUserDocumentUseCase _uploadUserDcoumentUseCase;
		private readonly ITelegramBotDocumentService _documentService;
		private readonly IEventManager _eventManager;

		public EventAttachmentHandler(IEventManager eventManager, ITelegramBotDocumentService documentService, UploadUserDocumentUseCase uploadDocument, IStore<long, CalendarEventBuilder> eventStore, IStore<long, UserState> userStateStore) : base(userStateStore)
		{
			_eventStore = eventStore;
			_uploadUserDcoumentUseCase = uploadDocument;
			_documentService = documentService;
			_eventManager = eventManager;
		}

		protected override UserState State => UserState.AwaitingAttachment;

		protected override async Task HandleInternalAsync(Update update)
		{
			var userId = update.Message!.Chat.Id;
			var eventBuilder = _eventStore.Get(userId);
			var attachment = update.Message.Document;

			if (attachment != null)
			{
				var fileDetails = await _documentService.GetFileDetails(attachment);
				var uploadResult = await _uploadUserDcoumentUseCase.Process(userId, fileDetails);

				var eventAttachment = new Attachment(fileDetails.FileName, uploadResult.Url);
				eventBuilder.WithAttachment(eventAttachment);

				_eventStore.Set(userId, eventBuilder);
			}

			_userState.Set(userId, UserState.None);

			var @event = eventBuilder.Build();
			await _eventManager.SaveEvent(@event);
		}
	}
}
