namespace MarketOtomasyon.Services
{
    public static class MaskingHelper
    {
        public static string MaskCardId(string cardId)
        {
            if (string.IsNullOrWhiteSpace(cardId)) return "";
            if (cardId.Length <= 8) return new string('*', cardId.Length);
            var start = cardId.Substring(0, 4);
            var end = cardId.Substring(cardId.Length - 4, 4);
            return $"{start}{new string('*', cardId.Length - 8)}{end}";
        }
    }
}


