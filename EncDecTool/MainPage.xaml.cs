using EncDecTool.Crypto;

namespace EncDecTool
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

		

		private void runBtn_Clicked(object sender, EventArgs e) {
			switch (iptTypeSel.SelectedIndex) {
				case 0: 
						//using (Aes aes = Aes.Create()) {
						//	aes.Key = Encoding.UTF8.GetBytes(pswBox.Text);
						//
						//	switch (actionSel.SelectedIndex) {
						//		case 0: {
						//				/*byte[] iptBytes = Encoding.UTF8.GetBytes(inputBox.Text);
						//				using (Aes aes = Aes.Create()) {
						//					aes.Key = Encoding.UTF8.GetBytes(pswBox.Text);
						//
						//					byte[] outBytes= aes.CreateEncryptor()
						//						.TransformFinalBlock(iptBytes,0,iptBytes.Length);
						//
						//					outputBox.Text = Convert.ToBase64String(outBytes);
						//				}*/
						//				byte[] iptBytes = Encoding.UTF8.GetBytes(inputBox.Text);
						//
						//				byte[] outBytes = aes.CreateEncryptor()
						//						.TransformFinalBlock(iptBytes, 0, iptBytes.Length);
						//
						//				outputBox.Text = Convert.ToBase64String(outBytes);
						//			}
						//			break;
						//		case 1: {
						//				byte[] iptBytes = Convert.FromBase64String(inputBox.Text);
						//
						//				byte[] outBytes = aes.CreateEncryptor()
						//						.TransformFinalBlock(iptBytes, 0, iptBytes.Length);
						//
						//				outputBox.Text = Encoding.UTF8.GetString(outBytes);
						//			}
						//			break;
						//		default:
						//			unknowError();
						//			break;
						//	}
						//}
						switch (actionSel.SelectedIndex) {
							case 0:
								outputBox.Text = ASE256.Encrypt(inputBox.Text, pswBox.Text);
								break;
							case 1:
								outputBox.Text = ASE256.Decrypt(inputBox.Text, pswBox.Text);
								break;
							default:
								unknowError();
								break;
						}
						break;
				default:
					unknowError();
					break;
			}
		}

        void unknowError() {
            outputBox.Text = "执行操作失败：未知错误";
        }
	}
}
