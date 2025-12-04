using System;
using System.Threading.Tasks;

namespace Onboarding.Application.Interfaces
{
    // Contract for creating and managing video meeting rooms (e.g., Daily.co)
    public interface IVideoConferenceService
    {
        // Creates a meeting room and returns the join URL and room ID
        Task<(string JoinUrl, string RoomId)> CreateMeetingRoomAsync(Guid applicationId, DateTime scheduledTime);

        // Optionally, logic to manage room access or recordings
        Task DeleteMeetingRoomAsync(string roomId);
    }
}