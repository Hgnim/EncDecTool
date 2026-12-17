using EncDecTool.Crypto;

namespace EncDecTool
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

		

		private void RunBtn_Clicked(object sender, EventArgs e) {
			void unknowError() {
				outputBox.Text = "执行操作失败：未知错误";
			}
			void cryptoError() {
				outputBox.Text = "执行操作失败：密文或密钥错误";
			}

			try {
				switch (actionSel.SelectedIndex) {
					case 0:
						switch (iptTypeSel.SelectedIndex) {
							case 0:
								switch (cryptoSel.SelectedIndex) {
									case 0:
										outputBox.Text = ASE256.HgV1.Encrypt(inputBox.Text, pswBox.Text);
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
						break;
					case 1:
						switch (iptTypeSel.SelectedIndex) {
							case 0:
								switch (cryptoSel.SelectedIndex) {
									case 0:
										outputBox.Text = ASE256.HgV1.Decrypt(inputBox.Text, pswBox.Text);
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
						break;
					default:
						unknowError();
						break;
				}
			} catch {
				cryptoError();
			}
		}
	}
}
