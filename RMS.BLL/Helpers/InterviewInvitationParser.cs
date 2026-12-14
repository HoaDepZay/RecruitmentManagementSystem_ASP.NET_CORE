using System;
using System.Linq;

namespace RMS.BLL.Helpers
{
    public static class InterviewInvitationParser
    {
        public static (string InterviewType, string InterviewTime, string InterviewLocation, string Note) Parse(string invitation)
        {
            const string prefix = "Mời phỏng vấn (";
            const string locationSeparator = " tại ";
            const string noteSeparator = ". Ghi chú: ";
            const string unavailable = "Chưa được cung cấp";

            // Định dạng nhiều dòng do DbSeeder tạo ra
            if (invitation != null && invitation.StartsWith("Thời gian:", StringComparison.OrdinalIgnoreCase))
            {
                var fields = invitation.Split('\n')
                    .Select(line => line.Split(':', 2))
                    .Where(parts => parts.Length == 2)
                    .ToDictionary(parts => parts[0].Trim(), parts => parts[1].Trim());

                string Get(string key) => fields.TryGetValue(key, out var value) ? value : unavailable;

                return (Get("Hình thức"), Get("Thời gian").Replace(" lúc ", " "),
                        Get("Địa điểm"), Get("Ghi chú"));
            }

            if (string.IsNullOrWhiteSpace(invitation)
                || !invitation.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return (unavailable, invitation?.Trim() ?? unavailable, unavailable, unavailable);
            }

            var typeEnd = invitation.IndexOf("): ", prefix.Length, StringComparison.Ordinal);
            var locationStart = typeEnd < 0
                ? -1
                : invitation.IndexOf(locationSeparator, typeEnd + 3, StringComparison.Ordinal);
            var noteStart = locationStart < 0
                ? -1
                : invitation.IndexOf(noteSeparator, locationStart + locationSeparator.Length, StringComparison.Ordinal);

            if (typeEnd < 0 || locationStart < 0 || noteStart < 0)
            {
                return (unavailable, invitation.Trim(), unavailable, unavailable);
            }

            return (
                invitation.Substring(prefix.Length, typeEnd - prefix.Length).Trim(),
                invitation.Substring(typeEnd + 3, locationStart - (typeEnd + 3)).Trim(),
                invitation.Substring(locationStart + locationSeparator.Length, noteStart - (locationStart + locationSeparator.Length)).Trim(),
                invitation.Substring(noteStart + noteSeparator.Length).Trim());
        }
    }
}