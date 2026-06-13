namespace Application.Helpers
{
	public static class PhoneHelper
	{
		public static string NormalizeVNPhone(string phone)
		{
			if (string.IsNullOrWhiteSpace(phone))
				return phone;

			phone = phone.Replace(" ", "").Replace("-", "");

			if (phone.StartsWith("+84"))
				return phone;

			if (phone.StartsWith("0"))
				return "+84" + phone[1..];

			if (phone.StartsWith("84"))
				return "+" + phone;

			return phone;
		}
	}
}
