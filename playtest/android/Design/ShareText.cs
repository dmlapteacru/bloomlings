using Android.Content;
using Bloomlings.Playtest.Design;

namespace Bloomlings.Playtest.Droid
{
    /// <summary>
    /// The full playtest's share sheet (the round statistics' Share, the owner's word of 2026-12-18): the system's chooser
    /// with the text as plain text, so it goes to a messenger, the mail or the clipboard.
    /// </summary>
    public sealed class ShareText : IShareText
    {
        private readonly Context _context;

        public ShareText(Context context)
        {
            _context = context;
        }

        public void Share(string title, string text)
        {
            var send = new Intent(Intent.ActionSend);
            send.SetType("text/plain");
            send.PutExtra(Intent.ExtraSubject, title);
            send.PutExtra(Intent.ExtraText, text);
            Intent? chooser = Intent.CreateChooser(send, title);
            if (chooser == null)
            {
                return;
            }

            chooser.AddFlags(ActivityFlags.NewTask);
            _context.StartActivity(chooser);
        }
    }
}
