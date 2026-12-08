using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace Restorant_Management
{
    internal static class IndustrialBrutalistTheme
    {
        // --- Kesin Koyu Endüstriyel Brütalist Renk Paleti ---
        public static readonly Color CanvasBg = ColorTranslator.FromHtml("#111111");
        public static readonly Color SurfaceBg = ColorTranslator.FromHtml("#1A1A1A");
        public static readonly Color InputBg = ColorTranslator.FromHtml("#222222");
        public static readonly Color AltRowBg = ColorTranslator.FromHtml("#202020");
        public static readonly Color HeaderBg = ColorTranslator.FromHtml("#2B2B2B");

        public static readonly Color BorderSubtle = ColorTranslator.FromHtml("#3D3D3D");
        public static readonly Color BorderStrong = ColorTranslator.FromHtml("#5E5E5E");

        public static readonly Color TextPrimary = ColorTranslator.FromHtml("#F2F0EB");
        public static readonly Color TextSecondary = ColorTranslator.FromHtml("#9A9790");

        public static readonly Color AccentPrimary = ColorTranslator.FromHtml("#D9381E");
        public static readonly Color AccentHover = ColorTranslator.FromHtml("#B82D16");

        public static readonly Color StatusSuccess = ColorTranslator.FromHtml("#2E6F40");
        public static readonly Color StatusSuccessHover = ColorTranslator.FromHtml("#245933");
        public static readonly Color StatusWarning = ColorTranslator.FromHtml("#B86B11");
        public static readonly Color StatusWarningHover = ColorTranslator.FromHtml("#94550C");
        public static readonly Color StatusDanger = ColorTranslator.FromHtml("#9E1B1B");
        public static readonly Color StatusDangerHover = ColorTranslator.FromHtml("#7D1414");

        public static readonly Color SelectedRowBg = ColorTranslator.FromHtml("#3A201C");

        // --- Standart Ölçek Sabitleri ---
        public const int HeaderHeight = 48;
        public const int ButtonHeight = 40;
        public const int SmallButtonHeight = 32;
        public const int InputHeight = 36;
        public const int OuterMargin = 24;
        public const int Gap = 12;
        public const int BlockGap = 20;
        public const int GridHeaderHeight = 40;
        public const int GridRowHeight = 34;

        private const string AppliedTag = "IB_THEME_APPLIED";
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private enum ButtonRole
        {
            Primary,
            Secondary,
            Success,
            Warning,
            Danger
        }

        // --- Tipografi Yardımcıları ---
        public static Font MonoFont(float size, FontStyle style = FontStyle.Bold)
        {
            return new Font("Consolas", size, style, GraphicsUnit.Point);
        }

        public static Font UiFont(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style, GraphicsUnit.Point);
        }

        private static string Upper(string text)
        {
            return string.IsNullOrEmpty(text) ? string.Empty : text.ToUpper(TrCulture);
        }

        // --- Ana Giriş Noktası ---
        public static void Apply(Control root)
        {
            if (root == null) return;
            if (Equals(root.Tag, AppliedTag)) return;

            EnableDoubleBufferingRecursive(root);

            if (root is loginForm lf)
            {
                ApplyLoginForm(lf);
            }
            else if (root is register rf)
            {
                ApplyRegisterForm(rf);
            }
            else if (root is resetPassword rp)
            {
                ApplyResetPasswordForm(rp);
            }
            else if (root is AuthenticationCode ac)
            {
                ApplyAuthenticationCodeForm(ac);
            }
            else if (root is homeScreen hs)
            {
                ApplyHomeScreen(hs);
            }
            else if (root is addProduct ap)
            {
                ApplyAddProductForm(ap);
            }
            else if (root is adminPanel adm)
            {
                ApplyAdminPanelForm(adm);
            }
            else if (root is KitchenForm kf)
            {
                ApplyKitchenForm(kf);
            }
            else if (root is WaiterForm wf)
            {
                ApplyWaiterForm(wf);
            }
            else if (root is ProductCard pc)
            {
                ApplyProductCard(pc);
            }
            else if (root is userCart uc)
            {
                ApplyUserCart(uc);
            }
            else if (root is KitchenOrderTracker kot)
            {
                ApplyKitchenOrderTracker(kot);
            }
            else if (root is Form genericForm)
            {
                ConfigureFormBase(genericForm, Upper(genericForm.Text), "SISTEM HAZIR");
            }

            root.Tag = AppliedTag;
        }

        // --- Form Temel Yapılandırması & Ortak 48px Üst Başlık Şeridi ---
        private static Panel ConfigureFormBase(Form form, string leftTitle, string rightStatus, Control? rightStatusControl = null)
        {
            form.SuspendLayout();
            form.BackColor = CanvasBg;
            form.ForeColor = TextPrimary;
            form.Font = UiFont(10f);
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormBorderStyle = FormBorderStyle.Sizable;
            EnableDoubleBuffering(form);

            Panel headerBar = new Panel
            {
                Name = "_ibHeaderBar",
                Dock = DockStyle.Top,
                Height = HeaderHeight,
                BackColor = HeaderBg,
                Padding = new Padding(20, 0, 20, 2)
            };
            EnableDoubleBuffering(headerBar);

            headerBar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.None;
                using (Brush accentBrush = new SolidBrush(AccentPrimary))
                {
                    // Sol endüstriyel işaret bloğu
                    e.Graphics.FillRectangle(accentBrush, 0, 0, 6, headerBar.Height - 2);
                    // Alt 2px endüstriyel ayırıcı çizgi
                    e.Graphics.FillRectangle(accentBrush, 0, headerBar.Height - 2, headerBar.Width, 2);
                }
            };

            Label lblTitle = new Label
            {
                Name = "_ibHeaderTitle",
                AutoSize = false,
                Dock = DockStyle.Left,
                Width = 560,
                Text = Upper(leftTitle),
                Font = MonoFont(11f, FontStyle.Bold),
                ForeColor = TextPrimary,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Panel rightPanel = new Panel
            {
                Name = "_ibHeaderRight",
                Dock = DockStyle.Right,
                Width = 380,
                BackColor = Color.Transparent
            };

            if (rightStatusControl != null)
            {
                Label prefix = new Label
                {
                    AutoSize = true,
                    Text = "OPERATOR // ",
                    Font = MonoFont(9.5f, FontStyle.Bold),
                    ForeColor = TextSecondary,
                    BackColor = Color.Transparent
                };

                rightStatusControl.Font = MonoFont(10f, FontStyle.Bold);
                rightStatusControl.ForeColor = AccentPrimary;
                rightStatusControl.BackColor = Color.Transparent;
                rightStatusControl.AutoSize = true;

                FlowLayoutPanel statusFlow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Right,
                    AutoSize = true,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = false,
                    BackColor = Color.Transparent,
                    Margin = Padding.Empty,
                    Padding = new Padding(0, 12, 0, 0)
                };
                prefix.Margin = new Padding(0, 1, 0, 0);
                rightStatusControl.Margin = new Padding(0, 0, 0, 0);
                statusFlow.Controls.Add(prefix);
                statusFlow.Controls.Add(rightStatusControl);
                rightPanel.Controls.Add(statusFlow);
            }
            else
            {
                Label lblStatus = new Label
                {
                    Name = "_ibHeaderStatus",
                    Dock = DockStyle.Fill,
                    Text = Upper(rightStatus),
                    Font = MonoFont(9.5f, FontStyle.Bold),
                    ForeColor = TextSecondary,
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleRight
                };
                rightPanel.Controls.Add(lblStatus);
            }

            headerBar.Controls.Add(rightPanel);
            headerBar.Controls.Add(lblTitle);

            Panel bodyCanvas = new Panel
            {
                Name = "_ibBodyCanvas",
                Dock = DockStyle.Fill,
                BackColor = CanvasBg,
                Padding = new Padding(OuterMargin)
            };
            EnableDoubleBuffering(bodyCanvas);

            form.Controls.Add(bodyCanvas);
            form.Controls.Add(headerBar);
            headerBar.SendToBack();
            bodyCanvas.BringToFront();

            return bodyCanvas;
        }

        private static Panel CreateSurfaceCard(int width = 440, bool withTopWarningStripe = true)
        {
            Panel card = new Panel
            {
                BackColor = SurfaceBg,
                Width = width,
                Padding = new Padding(28, withTopWarningStripe ? 28 : 24, 28, 24)
            };
            EnableDoubleBuffering(card);
            AttachBrutalistBorder(card, BorderStrong, 1, withTopWarningStripe ? AccentPrimary : (Color?)null, withTopWarningStripe ? 3 : 0);
            return card;
        }

        private static void CenterControlInParent(Panel parent, Control child)
        {
            void Reposition()
            {
                int availW = Math.Max(0, parent.ClientSize.Width - parent.Padding.Horizontal);
                int availH = Math.Max(0, parent.ClientSize.Height - parent.Padding.Vertical);
                int x = parent.Padding.Left + Math.Max(0, (availW - child.Width) / 2);
                int y = parent.Padding.Top + Math.Max(0, (availH - child.Height) / 2);
                child.Location = new Point(x, y);
            }

            Reposition();
            parent.Resize += (s, e) => Reposition();
            child.SizeChanged += (s, e) => Reposition();
        }

        private static void AttachBrutalistBorder(Control ctrl, Color borderColor, int thickness = 1, Color? topStripeColor = null, int topStripeThickness = 0)
        {
            ctrl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.None;
                using (Pen pen = new Pen(borderColor, thickness))
                {
                    int offset = thickness / 2;
                    e.Graphics.DrawRectangle(pen, offset, offset, ctrl.Width - thickness, ctrl.Height - thickness);
                }
                if (topStripeColor.HasValue && topStripeThickness > 0)
                {
                    using (Brush b = new SolidBrush(topStripeColor.Value))
                    {
                        e.Graphics.FillRectangle(b, 0, 0, ctrl.Width, topStripeThickness);
                    }
                }
            };
        }

        // --- Kontrol Stilleyicileri ---
        private static void StyleButton(Button btn, ButtonRole role, int height = ButtonHeight, string? overrideText = null)
        {
            if (!string.IsNullOrEmpty(overrideText))
            {
                btn.Text = overrideText;
            }
            else
            {
                btn.Text = Upper(btn.Text);
            }

            btn.Height = height;
            btn.FlatStyle = FlatStyle.Flat;
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;
            btn.Font = MonoFont(height <= SmallButtonHeight ? 9f : 10f, FontStyle.Bold);
            btn.ForeColor = TextPrimary;
            btn.TextAlign = ContentAlignment.MiddleCenter;

            switch (role)
            {
                case ButtonRole.Primary:
                    btn.BackColor = AccentPrimary;
                    btn.FlatAppearance.BorderSize = 2;
                    btn.FlatAppearance.BorderColor = AccentHover;
                    btn.FlatAppearance.MouseOverBackColor = AccentHover;
                    btn.FlatAppearance.MouseDownBackColor = StatusDanger;
                    break;
                case ButtonRole.Success:
                    btn.BackColor = StatusSuccess;
                    btn.FlatAppearance.BorderSize = 2;
                    btn.FlatAppearance.BorderColor = StatusSuccessHover;
                    btn.FlatAppearance.MouseOverBackColor = StatusSuccessHover;
                    btn.FlatAppearance.MouseDownBackColor = StatusSuccess;
                    break;
                case ButtonRole.Warning:
                    btn.BackColor = StatusWarning;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = BorderStrong;
                    btn.FlatAppearance.MouseOverBackColor = StatusWarningHover;
                    btn.FlatAppearance.MouseDownBackColor = StatusWarning;
                    break;
                case ButtonRole.Danger:
                    btn.BackColor = StatusDanger;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = StatusDanger;
                    btn.FlatAppearance.MouseOverBackColor = StatusDangerHover;
                    btn.FlatAppearance.MouseDownBackColor = StatusDanger;
                    break;
                case ButtonRole.Secondary:
                default:
                    btn.BackColor = InputBg;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = BorderStrong;
                    btn.FlatAppearance.MouseOverBackColor = HeaderBg;
                    btn.FlatAppearance.MouseDownBackColor = SurfaceBg;
                    break;
            }
        }

        /// <summary>
        /// Mevcut TextBox / ComboBox / NumericUpDown nesnesini silmeden 36px standart yükseklikte
        /// odak vurgulu (#D9381E) endüstriyel bir çerçeve içine sarar; Visible değişikliklerini senkronlar.
        /// </summary>
        private static Panel WrapInputControl(Control inputControl, int width)
        {
            Panel wrapper = new Panel
            {
                Name = "_ibWrap_" + inputControl.Name,
                Size = new Size(width, InputHeight),
                BackColor = InputBg,
                Margin = Padding.Empty,
                Visible = inputControl.Visible
            };
            EnableDoubleBuffering(wrapper);

            bool focused = false;
            wrapper.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.None;
                Color border = focused ? AccentPrimary : BorderSubtle;
                int thickness = focused ? 2 : 1;
                using (Pen p = new Pen(border, thickness))
                {
                    if (thickness == 1)
                    {
                        e.Graphics.DrawRectangle(p, 0, 0, wrapper.Width - 1, wrapper.Height - 1);
                    }
                    else
                    {
                        e.Graphics.DrawRectangle(p, 1, 1, wrapper.Width - 2, wrapper.Height - 2);
                    }
                }
            };

            inputControl.Enter += (s, e) => { focused = true; wrapper.Invalidate(); };
            inputControl.Leave += (s, e) => { focused = false; wrapper.Invalidate(); };
            inputControl.VisibleChanged += (s, e) => { wrapper.Visible = inputControl.Visible; };
            wrapper.Click += (s, e) => inputControl.Focus();

            if (inputControl is TextBox tb)
            {
                tb.BorderStyle = BorderStyle.None;
                tb.BackColor = InputBg;
                tb.ForeColor = TextPrimary;
                tb.Font = UiFont(10.5f);
                tb.Dock = DockStyle.None;
                tb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                int y = Math.Max(4, (InputHeight - tb.PreferredHeight) / 2);
                tb.Location = new Point(10, y);
                tb.Width = Math.Max(40, width - 20);
                wrapper.Resize += (s, e) =>
                {
                    tb.Width = Math.Max(40, wrapper.Width - 20);
                    tb.Top = Math.Max(4, (wrapper.Height - tb.Height) / 2);
                };
            }
            else if (inputControl is ComboBox cb)
            {
                cb.FlatStyle = FlatStyle.Flat;
                cb.BackColor = InputBg;
                cb.ForeColor = TextPrimary;
                cb.Font = UiFont(10.5f);
                cb.Dock = DockStyle.None;
                cb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                cb.Width = Math.Max(40, width - 12);
                int y = Math.Max(3, (InputHeight - cb.Height) / 2);
                cb.Location = new Point(6, y);
                wrapper.Resize += (s, e) =>
                {
                    cb.Width = Math.Max(40, wrapper.Width - 12);
                    cb.Top = Math.Max(3, (wrapper.Height - cb.Height) / 2);
                };
            }
            else if (inputControl is NumericUpDown nud)
            {
                nud.BorderStyle = BorderStyle.None;
                nud.BackColor = InputBg;
                nud.ForeColor = TextPrimary;
                nud.Font = MonoFont(11f, FontStyle.Bold);
                nud.TextAlign = HorizontalAlignment.Center;
                nud.Dock = DockStyle.None;
                nud.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                nud.Width = Math.Max(40, width - 12);
                int y = Math.Max(4, (InputHeight - nud.Height) / 2);
                nud.Location = new Point(6, y);
                wrapper.Resize += (s, e) =>
                {
                    nud.Width = Math.Max(40, wrapper.Width - 12);
                    nud.Top = Math.Max(4, (wrapper.Height - nud.Height) / 2);
                };
            }

            wrapper.Controls.Add(inputControl);
            return wrapper;
        }

        private static Label CreateFieldLabel(string text, int width)
        {
            return new Label
            {
                AutoSize = false,
                Width = width,
                Height = 18,
                Text = Upper(text),
                Font = MonoFont(8.5f, FontStyle.Bold),
                ForeColor = TextSecondary,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.BottomLeft,
                Margin = new Padding(0, 0, 0, 4)
            };
        }

        private static Label CreateSectionTitle(string text, int width)
        {
            return new Label
            {
                AutoSize = false,
                Width = width,
                Height = 26,
                Text = Upper(text),
                Font = MonoFont(12f, FontStyle.Bold),
                ForeColor = TextPrimary,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static Label CreateSectionSubtitle(string text, int width)
        {
            return new Label
            {
                AutoSize = false,
                Width = width,
                Height = 20,
                Text = Upper(text),
                Font = UiFont(9f, FontStyle.Regular),
                ForeColor = TextSecondary,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.TopLeft
            };
        }

        private static Panel CreateDivider(int width, Color? color = null)
        {
            return new Panel
            {
                Width = width,
                Height = 1,
                BackColor = color ?? BorderSubtle,
                Margin = Padding.Empty
            };
        }

        private static void StyleDataGridView(DataGridView dgv)
        {
            EnableDoubleBuffering(dgv);
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = CanvasBg;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.GridColor = BorderSubtle;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = GridHeaderHeight;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = HeaderBg,
                ForeColor = TextPrimary,
                Font = MonoFont(9.5f, FontStyle.Bold),
                SelectionBackColor = HeaderBg,
                SelectionForeColor = TextPrimary,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0)
            };

            dgv.RowTemplate.Height = GridRowHeight;
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SurfaceBg,
                ForeColor = TextPrimary,
                Font = UiFont(10f, FontStyle.Regular),
                SelectionBackColor = SelectedRowBg,
                SelectionForeColor = TextPrimary,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = AltRowBg,
                ForeColor = TextPrimary,
                Font = UiFont(10f, FontStyle.Regular),
                SelectionBackColor = SelectedRowBg,
                SelectionForeColor = TextPrimary,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0)
            };

            dgv.CellPainting += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == 0 && e.Graphics != null && dgv.Rows[e.RowIndex].Selected)
                {
                    e.PaintBackground(e.CellBounds, true);
                    e.PaintContent(e.CellBounds);
                    using (Brush b = new SolidBrush(AccentPrimary))
                    {
                        e.Graphics.FillRectangle(b, e.CellBounds.Left, e.CellBounds.Top, 4, e.CellBounds.Height);
                    }
                    e.Handled = true;
                }
            };
        }

        // --- 1. LOGIN FORM ---
        private static void ApplyLoginForm(loginForm form)
        {
            TextBox? userName = FindControl<TextBox>(form, "userName");
            TextBox? password = FindControl<TextBox>(form, "password");
            Button? btnLogin = FindControl<Button>(form, "login");
            Button? btnReset = FindControl<Button>(form, "passwordReset");
            Button? btnRegister = FindControl<Button>(form, "register");
            Button? btnGuest = FindControl<Button>(form, "btnGuest");

            form.Text = "RESTORAN POS // OTURUM AC";
            form.MinimumSize = new Size(760, 580);
            form.ClientSize = new Size(960, 640);

            Panel body = ConfigureFormBase(form, "POS TERMINALI // SISTEM GIRISI", "DURUM: HAZIR // YETKILENDIRME");

            const int cardW = 440;
            const int innerW = cardW - 56;
            Panel card = CreateSurfaceCard(cardW, true);

            FlowLayoutPanel stack = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(innerW, 0),
                MaximumSize = new Size(innerW, 0),
                Location = new Point(28, 28),
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };

            Label title = CreateSectionTitle("KIMLIK DOGRULAMA", innerW);
            title.Margin = new Padding(0, 0, 0, 2);
            Label sub = CreateSectionSubtitle("TERMİNAL ERİŞİMİ İÇİN KULLANICI BİLGİLERİNİ GİRİN", innerW);
            sub.Margin = new Padding(0, 0, 0, 16);
            Panel div1 = CreateDivider(innerW);
            div1.Margin = new Padding(0, 0, 0, 18);

            stack.Controls.Add(title);
            stack.Controls.Add(sub);
            stack.Controls.Add(div1);

            if (userName != null)
            {
                Label lblU = CreateFieldLabel("KULLANICI ADI", innerW);
                Panel wrapU = WrapInputControl(userName, innerW);
                wrapU.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(lblU);
                stack.Controls.Add(wrapU);
            }

            if (password != null)
            {
                Label lblP = CreateFieldLabel("SIFRE", innerW);
                Panel wrapP = WrapInputControl(password, innerW);
                wrapP.Margin = new Padding(0, 0, 0, BlockGap);
                stack.Controls.Add(lblP);
                stack.Controls.Add(wrapP);
            }

            if (btnLogin != null)
            {
                StyleButton(btnLogin, ButtonRole.Primary, ButtonHeight, "GIRIS YAP");
                btnLogin.Width = innerW;
                btnLogin.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(btnLogin);
            }

            // Yan yana iki ikincil aksiyon (Kayıt Ol / Şifremi Unuttum)
            TableLayoutPanel splitRow = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Width = innerW,
                Height = ButtonHeight,
                Margin = new Padding(0, 0, 0, Gap),
                BackColor = Color.Transparent
            };
            int halfW = (innerW - Gap) / 2;
            splitRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, halfW));
            splitRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Gap));
            splitRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, innerW - halfW - Gap));
            splitRow.RowStyles.Add(new RowStyle(SizeType.Absolute, ButtonHeight));

            if (btnRegister != null)
            {
                StyleButton(btnRegister, ButtonRole.Secondary, ButtonHeight, "KAYIT OL");
                btnRegister.Dock = DockStyle.Fill;
                btnRegister.Margin = Padding.Empty;
                splitRow.Controls.Add(btnRegister, 0, 0);
            }

            if (btnReset != null)
            {
                StyleButton(btnReset, ButtonRole.Secondary, ButtonHeight, "SIFREMI UNUTTUM");
                btnReset.Dock = DockStyle.Fill;
                btnReset.Margin = Padding.Empty;
                splitRow.Controls.Add(btnReset, 2, 0);
            }

            stack.Controls.Add(splitRow);

            if (btnGuest != null)
            {
                Panel div2 = CreateDivider(innerW);
                div2.Margin = new Padding(0, 4, 0, Gap);
                stack.Controls.Add(div2);

                StyleButton(btnGuest, ButtonRole.Secondary, ButtonHeight, "MISAFIR GIRISI");
                btnGuest.Width = innerW;
                btnGuest.FlatAppearance.BorderColor = BorderSubtle;
                btnGuest.ForeColor = TextSecondary;
                btnGuest.Margin = Padding.Empty;
                stack.Controls.Add(btnGuest);
            }

            card.Controls.Add(stack);
            card.Height = stack.PreferredSize.Height + 56;
            body.Controls.Add(card);
            CenterControlInParent(body, card);

            form.ResumeLayout(true);
        }

        // --- 2. REGISTER FORM ---
        private static void ApplyRegisterForm(register form)
        {
            TextBox? tbUser = FindControl<TextBox>(form, "username");
            TextBox? tbPass = FindControl<TextBox>(form, "password");
            TextBox? tbMail = FindControl<TextBox>(form, "maill");
            ComboBox? cbAccess = FindControl<ComboBox>(form, "access");
            Button? btnReg = FindControl<Button>(form, "registerButton");

            form.Text = "RESTORAN POS // KULLANICI KAYDI";
            form.MinimumSize = new Size(760, 580);
            form.ClientSize = new Size(960, 640);

            string statusText = ActiveUser.role == 1 ? "MOD: YONETICI KAYDI" : "MOD: YENI UYELIK";
            Panel body = ConfigureFormBase(form, "HESAP YONETIMI // KULLANICI KAYDI", statusText);

            const int cardW = 440;
            const int innerW = cardW - 56;
            Panel card = CreateSurfaceCard(cardW, true);

            FlowLayoutPanel stack = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(innerW, 0),
                MaximumSize = new Size(innerW, 0),
                Location = new Point(28, 28),
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };

            Label title = CreateSectionTitle("YENI KULLANICI OLUSTUR", innerW);
            title.Margin = new Padding(0, 0, 0, 2);
            Label sub = CreateSectionSubtitle("E-POSTA DOGRULAMASI ILE HESAP AKTIVASYONU", innerW);
            sub.Margin = new Padding(0, 0, 0, 16);
            Panel div = CreateDivider(innerW);
            div.Margin = new Padding(0, 0, 0, 18);

            stack.Controls.Add(title);
            stack.Controls.Add(sub);
            stack.Controls.Add(div);

            if (tbUser != null)
            {
                stack.Controls.Add(CreateFieldLabel("KULLANICI ADI", innerW));
                Panel wrap = WrapInputControl(tbUser, innerW);
                wrap.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(wrap);
            }

            if (tbPass != null)
            {
                tbPass.UseSystemPasswordChar = true;
                stack.Controls.Add(CreateFieldLabel("SIFRE", innerW));
                Panel wrap = WrapInputControl(tbPass, innerW);
                wrap.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(wrap);
            }

            if (tbMail != null)
            {
                stack.Controls.Add(CreateFieldLabel("E-POSTA ADRESI", innerW));
                Panel wrap = WrapInputControl(tbMail, innerW);
                wrap.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(wrap);
            }

            if (cbAccess != null)
            {
                Label lblRole = CreateFieldLabel("YETKI SEVIYESI", innerW);
                lblRole.Visible = cbAccess.Visible;
                cbAccess.VisibleChanged += (s, e) => lblRole.Visible = cbAccess.Visible;
                Panel wrap = WrapInputControl(cbAccess, innerW);
                wrap.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(lblRole);
                stack.Controls.Add(wrap);
            }

            if (btnReg != null)
            {
                StyleButton(btnReg, ButtonRole.Primary, ButtonHeight, "KAYIT ET");
                btnReg.Width = innerW;
                btnReg.Margin = new Padding(0, 8, 0, 0);
                stack.Controls.Add(btnReg);
            }

            void SyncCardHeight()
            {
                card.Height = stack.PreferredSize.Height + 56;
            }

            card.Controls.Add(stack);
            SyncCardHeight();
            stack.SizeChanged += (s, e) => SyncCardHeight();
            body.Controls.Add(card);
            CenterControlInParent(body, card);

            form.ResumeLayout(true);
        }

        // --- 3. RESET PASSWORD FORM ---
        private static void ApplyResetPasswordForm(resetPassword form)
        {
            TextBox? rstEmail = FindControl<TextBox>(form, "rstEmail");
            Button? btnResetPsw = FindControl<Button>(form, "btnResetPsw");
            TextBox? txtCode = FindControl<TextBox>(form, "txtCode");
            Button? btnCheckCode = FindControl<Button>(form, "btnCheckCode");
            TextBox? txtNewPsw = FindControl<TextBox>(form, "txtNewPsw");
            TextBox? txtNewPsw2 = FindControl<TextBox>(form, "txtNewPsw2");
            Button? btnChangePsw = FindControl<Button>(form, "btnChangePsw");

            form.Text = "RESTORAN POS // SIFRE SIFIRLAMA";
            form.MinimumSize = new Size(760, 580);
            form.ClientSize = new Size(960, 680);

            Panel body = ConfigureFormBase(form, "KIMLIK KURTARMA // SIFRE SIFIRLAMA", "3 ADIMLI DOGRULAMA");

            const int cardW = 440;
            const int innerW = cardW - 56;
            Panel card = CreateSurfaceCard(cardW, true);

            FlowLayoutPanel stack = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(innerW, 0),
                MaximumSize = new Size(innerW, 0),
                Location = new Point(28, 28),
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };

            Label title = CreateSectionTitle("SIFRE SIFIRLAMA PROSEDURU", innerW);
            title.Margin = new Padding(0, 0, 0, 2);
            Label sub = CreateSectionSubtitle("KAYITLI E-POSTA ADRESINIZE KOD GONDERIN", innerW);
            sub.Margin = new Padding(0, 0, 0, 16);
            Panel div1 = CreateDivider(innerW);
            div1.Margin = new Padding(0, 0, 0, 16);

            stack.Controls.Add(title);
            stack.Controls.Add(sub);
            stack.Controls.Add(div1);

            if (rstEmail != null)
            {
                stack.Controls.Add(CreateFieldLabel("1. KAYITLI E-POSTA", innerW));
                Panel wrap = WrapInputControl(rstEmail, innerW);
                wrap.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(wrap);
            }

            if (btnResetPsw != null)
            {
                StyleButton(btnResetPsw, ButtonRole.Primary, ButtonHeight, "KOD GONDER");
                btnResetPsw.Width = innerW;
                btnResetPsw.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(btnResetPsw);
            }

            if (txtCode != null)
            {
                Panel div2 = CreateDivider(innerW);
                div2.Margin = new Padding(0, 4, 0, 12);
                div2.Visible = txtCode.Visible;
                Label lblCode = CreateFieldLabel("2. DOGRULAMA KODU", innerW);
                lblCode.Visible = txtCode.Visible;
                Panel wrap = WrapInputControl(txtCode, innerW);
                wrap.Margin = new Padding(0, 0, 0, Gap);

                txtCode.VisibleChanged += (s, e) =>
                {
                    div2.Visible = txtCode.Visible;
                    lblCode.Visible = txtCode.Visible;
                };

                stack.Controls.Add(div2);
                stack.Controls.Add(lblCode);
                stack.Controls.Add(wrap);
            }

            if (btnCheckCode != null)
            {
                StyleButton(btnCheckCode, ButtonRole.Warning, ButtonHeight, "DOGRULA");
                btnCheckCode.Width = innerW;
                btnCheckCode.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(btnCheckCode);
            }

            if (txtNewPsw != null)
            {
                txtNewPsw.UseSystemPasswordChar = true;
                Panel div3 = CreateDivider(innerW);
                div3.Margin = new Padding(0, 4, 0, 12);
                div3.Visible = txtNewPsw.Visible;
                Label lblP1 = CreateFieldLabel("3. YENI SIFRE", innerW);
                lblP1.Visible = txtNewPsw.Visible;
                Panel wrap = WrapInputControl(txtNewPsw, innerW);
                wrap.Margin = new Padding(0, 0, 0, Gap);

                txtNewPsw.VisibleChanged += (s, e) =>
                {
                    div3.Visible = txtNewPsw.Visible;
                    lblP1.Visible = txtNewPsw.Visible;
                };

                stack.Controls.Add(div3);
                stack.Controls.Add(lblP1);
                stack.Controls.Add(wrap);
            }

            if (txtNewPsw2 != null)
            {
                txtNewPsw2.UseSystemPasswordChar = true;
                Label lblP2 = CreateFieldLabel("YENI SIFRE (TEKRAR)", innerW);
                lblP2.Visible = txtNewPsw2.Visible;
                Panel wrap = WrapInputControl(txtNewPsw2, innerW);
                wrap.Margin = new Padding(0, 0, 0, Gap);

                txtNewPsw2.VisibleChanged += (s, e) => { lblP2.Visible = txtNewPsw2.Visible; };

                stack.Controls.Add(lblP2);
                stack.Controls.Add(wrap);
            }

            if (btnChangePsw != null)
            {
                StyleButton(btnChangePsw, ButtonRole.Success, ButtonHeight, "ONAYLA");
                btnChangePsw.Width = innerW;
                btnChangePsw.Margin = new Padding(0, 4, 0, 0);
                stack.Controls.Add(btnChangePsw);
            }

            void SyncCardHeight()
            {
                card.Height = stack.PreferredSize.Height + 56;
            }

            card.Controls.Add(stack);
            SyncCardHeight();
            stack.SizeChanged += (s, e) => SyncCardHeight();
            body.Controls.Add(card);
            CenterControlInParent(body, card);

            form.ResumeLayout(true);
        }

        // --- 4. AUTHENTICATION CODE DIALOG ---
        private static void ApplyAuthenticationCodeForm(AuthenticationCode form)
        {
            TextBox? authKey = FindControl<TextBox>(form, "authKey");
            Button? button1 = FindControl<Button>(form, "button1");

            form.Text = "RESTORAN POS // KOD DOGRULAMA";
            form.MinimumSize = new Size(480, 340);
            form.ClientSize = new Size(560, 380);

            Panel body = ConfigureFormBase(form, "GUVENLIK // KOD DOGRULAMA", "E-POSTA ONAYI");

            const int cardW = 380;
            const int innerW = cardW - 56;
            Panel card = CreateSurfaceCard(cardW, true);

            FlowLayoutPanel stack = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(innerW, 0),
                MaximumSize = new Size(innerW, 0),
                Location = new Point(28, 28),
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };

            Label title = CreateSectionTitle("DOGRULAMA KODU", innerW);
            title.Margin = new Padding(0, 0, 0, 2);
            Label sub = CreateSectionSubtitle("6 HANELI ONAY KODUNU ASAGIYA GIRIN", innerW);
            sub.Margin = new Padding(0, 0, 0, 16);

            stack.Controls.Add(title);
            stack.Controls.Add(sub);

            if (authKey != null)
            {
                stack.Controls.Add(CreateFieldLabel("ONAY KODU", innerW));
                Panel wrap = WrapInputControl(authKey, innerW);
                authKey.Font = MonoFont(13f, FontStyle.Bold);
                authKey.TextAlign = HorizontalAlignment.Center;
                wrap.Margin = new Padding(0, 0, 0, BlockGap);
                stack.Controls.Add(wrap);
            }

            if (button1 != null)
            {
                string btnText = button1.Text == "button1" ? "DOGRULA" : button1.Text;
                StyleButton(button1, ButtonRole.Primary, ButtonHeight, btnText);
                button1.Width = innerW;
                button1.Margin = Padding.Empty;
                stack.Controls.Add(button1);
            }

            card.Controls.Add(stack);
            card.Height = stack.PreferredSize.Height + 56;
            body.Controls.Add(card);
            CenterControlInParent(body, card);

            form.ResumeLayout(true);
        }

        // --- 5. HOME SCREEN (ANA POS & MENÜ EKRANI) ---
        private static void ApplyHomeScreen(homeScreen form)
        {
            FlowLayoutPanel? products = FindControl<FlowLayoutPanel>(form, "products");
            FlowLayoutPanel? cart = FindControl<FlowLayoutPanel>(form, "cart");
            Button? getAll = FindControl<Button>(form, "getAll");
            Button? getFoods = FindControl<Button>(form, "getFoods");
            Button? getDeserts = FindControl<Button>(form, "getDeserts");
            Button? getBvg = FindControl<Button>(form, "getBvg");
            NumericUpDown? tableNo = FindControl<NumericUpDown>(form, "tableNo");
            Button? btnConfirmOrder = FindControl<Button>(form, "btnConfirmOrder");
            Label? label1 = FindControl<Label>(form, "label1");
            Label? lblTotPrice = FindControl<Label>(form, "lblTotPrice");
            Label? lblUser = FindControl<Label>(form, "lblUser");
            Button? addProductBtn = FindControl<Button>(form, "addProduct");
            Button? adminPanelBtn = FindControl<Button>(form, "adminPanel");

            form.Text = "RESTORAN POS // SIPARIS TERMINALI";
            form.MinimumSize = new Size(1160, 720);
            form.ClientSize = new Size(1480, 860);

            Panel body = ConfigureFormBase(form, "POS TERMINALI // MENU & SIPARIS", "CEVRIMICI", lblUser);

            // Ortalanmış simetrik ana ızgara (çok geniş monitörlerde max 1620px merkezlenir)
            Panel workspaceHost = new Panel
            {
                Name = "_ibWorkspaceHost",
                BackColor = Color.Transparent
            };
            EnableDoubleBuffering(workspaceHost);

            void LayoutWorkspace()
            {
                int availW = Math.Max(400, body.ClientSize.Width - body.Padding.Horizontal);
                int availH = Math.Max(300, body.ClientSize.Height - body.Padding.Vertical);
                int targetW = Math.Min(availW, 1620);
                workspaceHost.Size = new Size(targetW, availH);
                workspaceHost.Location = new Point(body.Padding.Left + (availW - targetW) / 2, body.Padding.Top);
            }

            TableLayoutPanel mainSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, BlockGap));
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 450F));
            mainSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // --- SOL KOLON: KATEGORİ FİLTRE ÇUBUĞU + ÜRÜN IZGARASI ---
            Panel leftSurface = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfaceBg,
                Padding = new Padding(16)
            };
            EnableDoubleBuffering(leftSurface);
            AttachBrutalistBorder(leftSurface, BorderSubtle, 1);

            TableLayoutPanel leftLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 14F));
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Kategori Filtre Barı (4 eşit sütun, simetrik)
            TableLayoutPanel filterBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            for (int i = 0; i < 4; i++)
            {
                filterBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }
            filterBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Button?[] catButtons = new[] { getAll, getFoods, getDeserts, getBvg };
            string[] catTitles = new[] { "HEPSI", "YEMEKLER", "TATLILAR", "ICECEKLER" };

            void SetActiveCategoryButton(Button? active)
            {
                foreach (Button? b in catButtons)
                {
                    if (b == null) continue;
                    bool isActive = b == active;
                    b.BackColor = isActive ? AccentPrimary : InputBg;
                    b.FlatAppearance.BorderSize = isActive ? 2 : 1;
                    b.FlatAppearance.BorderColor = isActive ? AccentHover : BorderStrong;
                    b.FlatAppearance.MouseOverBackColor = isActive ? AccentHover : HeaderBg;
                }
            }

            for (int i = 0; i < catButtons.Length; i++)
            {
                Button? btn = catButtons[i];
                if (btn == null) continue;
                StyleButton(btn, i == 0 ? ButtonRole.Primary : ButtonRole.Secondary, ButtonHeight, catTitles[i]);
                btn.Dock = DockStyle.Fill;
                btn.Margin = new Padding(i == 0 ? 0 : 6, 4, i == catButtons.Length - 1 ? 0 : 6, 4);
                Button captured = btn;
                btn.Click += (s, e) => SetActiveCategoryButton(captured);
                filterBar.Controls.Add(btn, i, 0);
            }

            Panel filterDivider = new Panel
            {
                Dock = DockStyle.Top,
                Height = 2,
                BackColor = BorderSubtle,
                Margin = new Padding(0, 6, 0, 6)
            };

            if (products != null)
            {
                products.Dock = DockStyle.Fill;
                products.BackColor = CanvasBg;
                products.AutoScroll = true;
                products.WrapContents = true;
                products.Padding = new Padding(10);
                products.BorderStyle = BorderStyle.FixedSingle;
                EnableDoubleBuffering(products);
            }

            leftLayout.Controls.Add(filterBar, 0, 0);
            leftLayout.Controls.Add(filterDivider, 0, 1);
            if (products != null) leftLayout.Controls.Add(products, 0, 2);
            leftSurface.Controls.Add(leftLayout);

            // --- SAĞ KOLON: SİPARİŞ SEPETİ & ÖDEME / YÖNETİM ---
            Panel rightSurface = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfaceBg,
                Padding = new Padding(16)
            };
            EnableDoubleBuffering(rightSurface);
            AttachBrutalistBorder(rightSurface, BorderStrong, 1, AccentPrimary, 3);

            TableLayoutPanel rightLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label cartHeader = new Label
            {
                Dock = DockStyle.Fill,
                Text = "AKTIF SIPARIS SEPETI",
                Font = MonoFont(10.5f, FontStyle.Bold),
                ForeColor = TextPrimary,
                BackColor = HeaderBg,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0),
                Margin = new Padding(0, 0, 0, 8)
            };
            AttachBrutalistBorder(cartHeader, BorderSubtle, 1);

            if (cart != null)
            {
                cart.Dock = DockStyle.Fill;
                cart.FlowDirection = FlowDirection.TopDown;
                cart.WrapContents = false;
                cart.AutoScroll = true;
                cart.BackColor = CanvasBg;
                cart.BorderStyle = BorderStyle.FixedSingle;
                cart.Padding = new Padding(6);
                cart.Margin = new Padding(0, 8, 0, 12);
                EnableDoubleBuffering(cart);

                cart.Resize += (s, e) =>
                {
                    int targetItemW = Math.Max(220, cart.ClientSize.Width - 25);
                    foreach (Control c in cart.Controls)
                    {
                        c.Width = targetItemW;
                    }
                };
            }

            // Alt Checkout & Admin Blok
            Panel footerBlock = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = new Padding(0, 4, 0, 0)
            };

            FlowLayoutPanel footerStack = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };

            const int sideInnerW = 418;

            // Masa No + Toplam Tutar özet kutusu
            Panel summaryBox = new Panel
            {
                Width = sideInnerW,
                Height = 76,
                BackColor = HeaderBg,
                Margin = new Padding(0, 0, 0, Gap),
                Padding = new Padding(12, 8, 12, 8)
            };
            AttachBrutalistBorder(summaryBox, BorderStrong, 1);

            TableLayoutPanel sumGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            sumGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
            sumGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            sumGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            sumGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));

            Label lblTableCaption = new Label
            {
                Dock = DockStyle.Fill,
                Text = "MASA NO",
                Font = MonoFont(8.5f, FontStyle.Bold),
                ForeColor = TextSecondary,
                TextAlign = ContentAlignment.MiddleLeft
            };
            sumGrid.Controls.Add(lblTableCaption, 0, 0);

            if (label1 != null)
            {
                label1.AutoSize = false;
                label1.Dock = DockStyle.Fill;
                label1.Text = "TOPLAM TUTAR";
                label1.Font = MonoFont(8.5f, FontStyle.Bold);
                label1.ForeColor = TextSecondary;
                label1.BackColor = Color.Transparent;
                label1.TextAlign = ContentAlignment.MiddleRight;
                sumGrid.Controls.Add(label1, 1, 0);
            }

            if (tableNo != null)
            {
                Panel wrapTable = WrapInputControl(tableNo, 100);
                wrapTable.Margin = new Padding(0, 2, 0, 0);
                sumGrid.Controls.Add(wrapTable, 0, 1);
            }

            if (lblTotPrice != null)
            {
                lblTotPrice.AutoSize = false;
                lblTotPrice.Dock = DockStyle.Fill;
                lblTotPrice.Font = MonoFont(16f, FontStyle.Bold);
                lblTotPrice.ForeColor = TextPrimary;
                lblTotPrice.BackColor = Color.Transparent;
                lblTotPrice.TextAlign = ContentAlignment.MiddleRight;
                sumGrid.Controls.Add(lblTotPrice, 1, 1);
            }

            summaryBox.Controls.Add(sumGrid);
            footerStack.Controls.Add(summaryBox);

            if (btnConfirmOrder != null)
            {
                StyleButton(btnConfirmOrder, ButtonRole.Primary, ButtonHeight, "SIPARISI GONDER");
                btnConfirmOrder.Width = sideInnerW;
                btnConfirmOrder.Margin = new Padding(0, 0, 0, Gap);
                footerStack.Controls.Add(btnConfirmOrder);
            }

            // Yönetici aksiyonları (Görünürlük homeScreen_Load içindeki role göre korunur)
            bool showAdminRow = (addProductBtn != null && addProductBtn.Visible) || (adminPanelBtn != null && adminPanelBtn.Visible);
            if (addProductBtn != null || adminPanelBtn != null)
            {
                TableLayoutPanel adminRow = new TableLayoutPanel
                {
                    ColumnCount = 3,
                    RowCount = 1,
                    Width = sideInnerW,
                    Height = ButtonHeight,
                    Margin = Padding.Empty,
                    BackColor = Color.Transparent,
                    Visible = showAdminRow
                };
                int halfSide = (sideInnerW - Gap) / 2;
                adminRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, halfSide));
                adminRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Gap));
                adminRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, sideInnerW - halfSide - Gap));
                adminRow.RowStyles.Add(new RowStyle(SizeType.Absolute, ButtonHeight));

                if (addProductBtn != null)
                {
                    StyleButton(addProductBtn, ButtonRole.Secondary, ButtonHeight, "URUN EKLE");
                    addProductBtn.Dock = DockStyle.Fill;
                    addProductBtn.Margin = Padding.Empty;
                    adminRow.Controls.Add(addProductBtn, 0, 0);
                }

                if (adminPanelBtn != null)
                {
                    StyleButton(adminPanelBtn, ButtonRole.Secondary, ButtonHeight, "KULLANICI EKLE");
                    adminPanelBtn.Dock = DockStyle.Fill;
                    adminPanelBtn.Margin = Padding.Empty;
                    adminRow.Controls.Add(adminPanelBtn, 2, 0);
                }

                footerStack.Controls.Add(adminRow);
            }

            footerBlock.Controls.Add(footerStack);

            rightLayout.Controls.Add(cartHeader, 0, 0);
            if (cart != null) rightLayout.Controls.Add(cart, 0, 1);
            rightLayout.Controls.Add(footerBlock, 0, 2);
            rightSurface.Controls.Add(rightLayout);

            mainSplit.Controls.Add(leftSurface, 0, 0);
            mainSplit.Controls.Add(rightSurface, 2, 0);

            workspaceHost.Controls.Add(mainSplit);
            body.Controls.Add(workspaceHost);
            LayoutWorkspace();
            body.Resize += (s, e) => LayoutWorkspace();

            form.ResumeLayout(true);
        }

        // --- 6. ADD PRODUCT FORM ---
        private static void ApplyAddProductForm(addProduct form)
        {
            TextBox? foodName = FindControl<TextBox>(form, "foodName");
            TextBox? foodPrice = FindControl<TextBox>(form, "foodPrice");
            ComboBox? type = FindControl<ComboBox>(form, "type");
            TextBox? textBox1 = FindControl<TextBox>(form, "textBox1");
            Button? addProd = FindControl<Button>(form, "addProd");
            Button? addPicture = FindControl<Button>(form, "addPicture");

            form.Text = "RESTORAN POS // YENI URUN EKLE";
            form.MinimumSize = new Size(760, 580);
            form.ClientSize = new Size(960, 640);

            Panel body = ConfigureFormBase(form, "ENVANTER YONETIMI // URUN EKLE", "KATALOG KAYDI");

            const int cardW = 460;
            const int innerW = cardW - 56;
            Panel card = CreateSurfaceCard(cardW, true);

            FlowLayoutPanel stack = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(innerW, 0),
                MaximumSize = new Size(innerW, 0),
                Location = new Point(28, 28),
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };

            Label title = CreateSectionTitle("URUN BILGILERI", innerW);
            title.Margin = new Padding(0, 0, 0, 2);
            Label sub = CreateSectionSubtitle("MENU KATALOGUNA YENI URUN TANIMLA", innerW);
            sub.Margin = new Padding(0, 0, 0, 16);
            Panel div = CreateDivider(innerW);
            div.Margin = new Padding(0, 0, 0, 18);

            stack.Controls.Add(title);
            stack.Controls.Add(sub);
            stack.Controls.Add(div);

            if (foodName != null)
            {
                stack.Controls.Add(CreateFieldLabel("URUN ADI", innerW));
                Panel wrap = WrapInputControl(foodName, innerW);
                wrap.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(wrap);
            }

            if (foodPrice != null)
            {
                stack.Controls.Add(CreateFieldLabel("BIRIM FIYAT (TL)", innerW));
                Panel wrap = WrapInputControl(foodPrice, innerW);
                foodPrice.Font = MonoFont(10.5f, FontStyle.Bold);
                wrap.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(wrap);
            }

            if (type != null)
            {
                stack.Controls.Add(CreateFieldLabel("KATEGORI", innerW));
                Panel wrap = WrapInputControl(type, innerW);
                wrap.Margin = new Padding(0, 0, 0, Gap);
                stack.Controls.Add(wrap);
            }

            if (textBox1 != null)
            {
                stack.Controls.Add(CreateFieldLabel("URUN KODU", innerW));
                Panel wrap = WrapInputControl(textBox1, innerW);
                textBox1.Font = MonoFont(10.5f, FontStyle.Bold);
                wrap.Margin = new Padding(0, 0, 0, BlockGap);
                stack.Controls.Add(wrap);
            }

            TableLayoutPanel btnRow = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Width = innerW,
                Height = ButtonHeight,
                Margin = Padding.Empty,
                BackColor = Color.Transparent
            };
            int halfW = (innerW - Gap) / 2;
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, halfW));
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Gap));
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, innerW - halfW - Gap));
            btnRow.RowStyles.Add(new RowStyle(SizeType.Absolute, ButtonHeight));

            if (addPicture != null)
            {
                string picText = addPicture.Text == "button1" ? "GORSEL SEC" : addPicture.Text;
                StyleButton(addPicture, ButtonRole.Secondary, ButtonHeight, picText);
                addPicture.Dock = DockStyle.Fill;
                addPicture.Margin = Padding.Empty;
                btnRow.Controls.Add(addPicture, 0, 0);
            }

            if (addProd != null)
            {
                StyleButton(addProd, ButtonRole.Primary, ButtonHeight, "URUN EKLE");
                addProd.Dock = DockStyle.Fill;
                addProd.Margin = Padding.Empty;
                btnRow.Controls.Add(addProd, 2, 0);
            }

            stack.Controls.Add(btnRow);

            card.Controls.Add(stack);
            card.Height = stack.PreferredSize.Height + 56;
            body.Controls.Add(card);
            CenterControlInParent(body, card);

            form.ResumeLayout(true);
        }

        // --- 7. ADMIN PANEL FORM ---
        private static void ApplyAdminPanelForm(adminPanel form)
        {
            DataGridView? salesDetails = FindControl<DataGridView>(form, "salesDetails");
            Button? refreshData = FindControl<Button>(form, "refreshData");
            Label? totalRevenueLabel = FindControl<Label>(form, "totalRevenueLabel");
            Button? addUser = FindControl<Button>(form, "addUser");

            form.Text = "RESTORAN POS // YONETIM & SATIS ANALIZI";
            form.MinimumSize = new Size(980, 620);
            form.ClientSize = new Size(1320, 780);

            Panel body = ConfigureFormBase(form, "YONETIM PANELI // SATIS RAPORLARI", "CANLI VERI // SQL");

            Panel workspaceHost = new Panel
            {
                Name = "_ibAdminHost",
                BackColor = Color.Transparent
            };
            EnableDoubleBuffering(workspaceHost);

            void LayoutAdmin()
            {
                int availW = Math.Max(400, body.ClientSize.Width - body.Padding.Horizontal);
                int availH = Math.Max(300, body.ClientSize.Height - body.Padding.Vertical);
                int targetW = Math.Min(availW, 1440);
                workspaceHost.Size = new Size(targetW, availH);
                workspaceHost.Location = new Point(body.Padding.Left + (availW - targetW) / 2, body.Padding.Top);
            }

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, BlockGap));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Üst KPI ve Aksiyon Şeridi
            Panel kpiBar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfaceBg,
                Padding = new Padding(20, 14, 20, 14)
            };
            EnableDoubleBuffering(kpiBar);
            AttachBrutalistBorder(kpiBar, BorderStrong, 1);
            kpiBar.Paint += (s, e) =>
            {
                using (Brush b = new SolidBrush(AccentPrimary))
                {
                    e.Graphics.FillRectangle(b, 0, 0, 5, kpiBar.Height);
                }
            };

            if (totalRevenueLabel != null)
            {
                totalRevenueLabel.AutoSize = false;
                totalRevenueLabel.Dock = DockStyle.Left;
                totalRevenueLabel.Width = 520;
                totalRevenueLabel.Font = MonoFont(14f, FontStyle.Bold);
                totalRevenueLabel.ForeColor = TextPrimary;
                totalRevenueLabel.BackColor = Color.Transparent;
                totalRevenueLabel.TextAlign = ContentAlignment.MiddleLeft;
                kpiBar.Controls.Add(totalRevenueLabel);
            }

            FlowLayoutPanel actionButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = new Padding(0, 4, 0, 0)
            };

            if (refreshData != null)
            {
                StyleButton(refreshData, ButtonRole.Secondary, ButtonHeight, "YENILE");
                refreshData.Width = 160;
                refreshData.Margin = new Padding(0, 0, Gap, 0);
                actionButtons.Controls.Add(refreshData);
            }

            if (addUser != null)
            {
                string userBtnText = addUser.Text == "button1" ? "KULLANICI EKLE" : addUser.Text;
                StyleButton(addUser, ButtonRole.Primary, ButtonHeight, userBtnText);
                addUser.Width = 200;
                addUser.Margin = Padding.Empty;
                actionButtons.Controls.Add(addUser);
            }

            kpiBar.Controls.Add(actionButtons);

            // Tablo Kartı
            Panel gridCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfaceBg,
                Padding = new Padding(16)
            };
            EnableDoubleBuffering(gridCard);
            AttachBrutalistBorder(gridCard, BorderSubtle, 1);

            if (salesDetails != null)
            {
                salesDetails.Dock = DockStyle.Fill;
                StyleDataGridView(salesDetails);
                gridCard.Controls.Add(salesDetails);
            }

            layout.Controls.Add(kpiBar, 0, 0);
            layout.Controls.Add(gridCard, 0, 2);

            workspaceHost.Controls.Add(layout);
            body.Controls.Add(workspaceHost);
            LayoutAdmin();
            body.Resize += (s, e) => LayoutAdmin();

            form.ResumeLayout(true);
        }

        // --- 8. KITCHEN FORM ---
        private static void ApplyKitchenForm(KitchenForm form)
        {
            FlowLayoutPanel? flowKitchen = FindControl<FlowLayoutPanel>(form, "flowKitchen");

            form.Text = "RESTORAN POS // MUTFAK EKRANI";
            form.MinimumSize = new Size(920, 600);
            form.ClientSize = new Size(1280, 760);

            Panel body = ConfigureFormBase(form, "MUTFAK // SIPARIS HAZIRLIK HATTI", "AKTIF KUYRUK");

            Panel centerSurface = new Panel
            {
                BackColor = SurfaceBg,
                Padding = new Padding(20)
            };
            EnableDoubleBuffering(centerSurface);
            AttachBrutalistBorder(centerSurface, BorderStrong, 1, AccentPrimary, 3);

            void LayoutCenter()
            {
                int availW = Math.Max(400, body.ClientSize.Width - body.Padding.Horizontal);
                int availH = Math.Max(300, body.ClientSize.Height - body.Padding.Vertical);
                int targetW = Math.Min(availW, 1120);
                centerSurface.Size = new Size(targetW, availH);
                centerSurface.Location = new Point(body.Padding.Left + (availW - targetW) / 2, body.Padding.Top);
            }

            Label sectionLbl = new Label
            {
                Dock = DockStyle.Top,
                Height = 36,
                Text = "BEKLEYEN MUTFAK KALEMLERI",
                Font = MonoFont(10.5f, FontStyle.Bold),
                ForeColor = TextPrimary,
                BackColor = HeaderBg,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 12, 0)
            };
            AttachBrutalistBorder(sectionLbl, BorderSubtle, 1);

            if (flowKitchen != null)
            {
                flowKitchen.Dock = DockStyle.Fill;
                flowKitchen.BackColor = CanvasBg;
                flowKitchen.AutoScroll = true;
                flowKitchen.Padding = new Padding(12);
                flowKitchen.BorderStyle = BorderStyle.FixedSingle;
                EnableDoubleBuffering(flowKitchen);
                centerSurface.Controls.Add(flowKitchen);
            }

            centerSurface.Controls.Add(sectionLbl);
            sectionLbl.SendToBack();
            if (flowKitchen != null) flowKitchen.BringToFront();

            body.Controls.Add(centerSurface);
            LayoutCenter();
            body.Resize += (s, e) => LayoutCenter();

            form.ResumeLayout(true);
        }

        // --- 9. WAITER FORM ---
        private static void ApplyWaiterForm(WaiterForm form)
        {
            FlowLayoutPanel? flwActiveOrders = FindControl<FlowLayoutPanel>(form, "flwActiveOrders");

            form.Text = "RESTORAN POS // GARSON SERVIS PANELI";
            form.MinimumSize = new Size(920, 600);
            form.ClientSize = new Size(1280, 760);

            Panel body = ConfigureFormBase(form, "GARSON // AKTIF SERVIS TAKIBI", "SALON DURUMU");

            Panel centerSurface = new Panel
            {
                BackColor = SurfaceBg,
                Padding = new Padding(20)
            };
            EnableDoubleBuffering(centerSurface);
            AttachBrutalistBorder(centerSurface, BorderStrong, 1, AccentPrimary, 3);

            void LayoutCenter()
            {
                int availW = Math.Max(400, body.ClientSize.Width - body.Padding.Horizontal);
                int availH = Math.Max(300, body.ClientSize.Height - body.Padding.Vertical);
                int targetW = Math.Min(availW, 1120);
                centerSurface.Size = new Size(targetW, availH);
                centerSurface.Location = new Point(body.Padding.Left + (availW - targetW) / 2, body.Padding.Top);
            }

            Label sectionLbl = new Label
            {
                Dock = DockStyle.Top,
                Height = 36,
                Text = "AKTIF MASA SIPARISLERI",
                Font = MonoFont(10.5f, FontStyle.Bold),
                ForeColor = TextPrimary,
                BackColor = HeaderBg,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 12, 0)
            };
            AttachBrutalistBorder(sectionLbl, BorderSubtle, 1);

            if (flwActiveOrders != null)
            {
                flwActiveOrders.Dock = DockStyle.Fill;
                flwActiveOrders.BackColor = CanvasBg;
                flwActiveOrders.AutoScroll = true;
                flwActiveOrders.Padding = new Padding(12);
                flwActiveOrders.BorderStyle = BorderStyle.FixedSingle;
                EnableDoubleBuffering(flwActiveOrders);
                centerSurface.Controls.Add(flwActiveOrders);
            }

            centerSurface.Controls.Add(sectionLbl);
            sectionLbl.SendToBack();
            if (flwActiveOrders != null) flwActiveOrders.BringToFront();

            body.Controls.Add(centerSurface);
            LayoutCenter();
            body.Resize += (s, e) => LayoutCenter();

            form.ResumeLayout(true);
        }

        // --- 10. PRODUCT CARD (USERCONTROL) ---
        private static void ApplyProductCard(ProductCard card)
        {
            PictureBox? pic = FindControl<PictureBox>(card, "productPicture");
            Label? lblName = FindControl<Label>(card, "lblName");
            Label? lblPrice = FindControl<Label>(card, "lblPrice");
            Button? btnAdd = FindControl<Button>(card, "btnAdd");

            card.SuspendLayout();
            card.Size = new Size(228, 286);
            card.BackColor = SurfaceBg;
            card.ForeColor = TextPrimary;
            card.Padding = new Padding(12);
            EnableDoubleBuffering(card);

            bool hovered = false;
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.None;
                Color border = hovered ? AccentPrimary : BorderSubtle;
                int thickness = hovered ? 2 : 1;
                using (Pen p = new Pen(border, thickness))
                {
                    if (thickness == 1)
                        e.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
                    else
                        e.Graphics.DrawRectangle(p, 1, 1, card.Width - 2, card.Height - 2);
                }
                using (Brush topBar = new SolidBrush(hovered ? AccentPrimary : BorderStrong))
                {
                    e.Graphics.FillRectangle(topBar, 0, 0, card.Width, 3);
                }
            };

            void BindHover(Control c)
            {
                c.MouseEnter += (s, e) => { hovered = true; card.Invalidate(); };
                c.MouseLeave += (s, e) => { hovered = false; card.Invalidate(); };
            }
            BindHover(card);

            const int innerW = 204;

            if (pic != null)
            {
                pic.Location = new Point(12, 14);
                pic.Size = new Size(innerW, 126);
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.BackColor = InputBg;
                pic.BorderStyle = BorderStyle.FixedSingle;
                BindHover(pic);
            }

            if (lblName != null)
            {
                lblName.AutoSize = false;
                lblName.Location = new Point(12, 148);
                lblName.Size = new Size(innerW, 42);
                lblName.Font = UiFont(10.5f, FontStyle.Bold);
                lblName.ForeColor = TextPrimary;
                lblName.BackColor = Color.Transparent;
                lblName.TextAlign = ContentAlignment.MiddleCenter;
                lblName.AutoEllipsis = true;
                BindHover(lblName);
            }

            if (lblPrice != null)
            {
                lblPrice.AutoSize = false;
                lblPrice.Location = new Point(12, 194);
                lblPrice.Size = new Size(innerW, 30);
                lblPrice.Font = MonoFont(12.5f, FontStyle.Bold);
                lblPrice.ForeColor = TextPrimary;
                lblPrice.BackColor = HeaderBg;
                lblPrice.TextAlign = ContentAlignment.MiddleCenter;
                AttachBrutalistBorder(lblPrice, BorderSubtle, 1);
                BindHover(lblPrice);
            }

            if (btnAdd != null)
            {
                StyleButton(btnAdd, ButtonRole.Primary, ButtonHeight, "SEPETE EKLE");
                btnAdd.Location = new Point(12, 234);
                btnAdd.Size = new Size(innerW, ButtonHeight);
                BindHover(btnAdd);
            }

            card.ResumeLayout(true);
        }

        // --- 11. USER CART ITEM (USERCONTROL) ---
        private static void ApplyUserCart(userCart item)
        {
            PictureBox? pic = FindControl<PictureBox>(item, "pictureShow");
            Label? lblName = FindControl<Label>(item, "lblName");
            Label? lblPrice = FindControl<Label>(item, "lblPrice");
            Label? lblQty = FindControl<Label>(item, "lblQuantitiy");
            Button? btnPlus = FindControl<Button>(item, "btnPlus");
            Button? btnMinus = FindControl<Button>(item, "btnMinus");

            item.SuspendLayout();
            item.Size = new Size(388, 78);
            item.BackColor = SurfaceBg;
            item.ForeColor = TextPrimary;
            EnableDoubleBuffering(item);
            AttachBrutalistBorder(item, BorderSubtle, 1);

            if (pic != null)
            {
                pic.Size = new Size(54, 54);
                pic.Location = new Point(12, 12);
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.BackColor = InputBg;
                pic.BorderStyle = BorderStyle.FixedSingle;
            }

            if (lblName != null)
            {
                lblName.AutoSize = false;
                lblName.Font = UiFont(10f, FontStyle.Bold);
                lblName.ForeColor = TextPrimary;
                lblName.BackColor = Color.Transparent;
                lblName.TextAlign = ContentAlignment.MiddleLeft;
                lblName.AutoEllipsis = true;
            }

            if (btnMinus != null)
            {
                StyleButton(btnMinus, ButtonRole.Danger, SmallButtonHeight, "-1");
                btnMinus.Size = new Size(34, SmallButtonHeight);
            }

            if (lblQty != null)
            {
                lblQty.AutoSize = false;
                lblQty.Font = MonoFont(10f, FontStyle.Bold);
                lblQty.ForeColor = TextPrimary;
                lblQty.BackColor = HeaderBg;
                lblQty.TextAlign = ContentAlignment.MiddleCenter;
                lblQty.Size = new Size(40, SmallButtonHeight);
                AttachBrutalistBorder(lblQty, BorderSubtle, 1);
            }

            if (btnPlus != null)
            {
                StyleButton(btnPlus, ButtonRole.Secondary, SmallButtonHeight, "+1");
                btnPlus.Size = new Size(34, SmallButtonHeight);
            }

            if (lblPrice != null)
            {
                lblPrice.AutoSize = false;
                lblPrice.Font = MonoFont(10.5f, FontStyle.Bold);
                lblPrice.ForeColor = TextPrimary;
                lblPrice.BackColor = Color.Transparent;
                lblPrice.TextAlign = ContentAlignment.MiddleRight;
                lblPrice.Size = new Size(105, SmallButtonHeight);
            }

            void LayoutCartRow()
            {
                int w = item.ClientSize.Width;
                int leftEdge = pic != null ? pic.Right + 12 : 12;
                int topY = 10;
                int botY = 38;

                if (lblName != null)
                {
                    lblName.Location = new Point(leftEdge, topY);
                    lblName.Size = new Size(Math.Max(80, w - leftEdge - 12), 24);
                }

                int cursor = leftEdge;
                if (btnMinus != null && btnMinus.Visible)
                {
                    btnMinus.Location = new Point(cursor, botY);
                    cursor = btnMinus.Right + 4;
                }
                if (lblQty != null)
                {
                    lblQty.Location = new Point(cursor, botY);
                    cursor = lblQty.Right + 4;
                }
                if (btnPlus != null && btnPlus.Visible)
                {
                    btnPlus.Location = new Point(cursor, botY);
                }

                if (lblPrice != null)
                {
                    lblPrice.Location = new Point(Math.Max(cursor + 8, w - 12 - lblPrice.Width), botY);
                }
            }

            LayoutCartRow();
            item.Resize += (s, e) => LayoutCartRow();
            if (btnMinus != null) btnMinus.VisibleChanged += (s, e) => LayoutCartRow();
            if (btnPlus != null) btnPlus.VisibleChanged += (s, e) => LayoutCartRow();

            item.ResumeLayout(true);
        }

        // --- 12. KITCHEN ORDER TRACKER (USERCONTROL) ---
        private static void ApplyKitchenOrderTracker(KitchenOrderTracker tracker)
        {
            Label? orderNumber = FindControl<Label>(tracker, "orderNumber");
            Label? orderDetails = FindControl<Label>(tracker, "orderDetails");
            Button? accept = FindControl<Button>(tracker, "accept");
            Button? reject = FindControl<Button>(tracker, "reject");

            tracker.SuspendLayout();
            tracker.Size = new Size(640, 152);
            tracker.BackColor = SurfaceBg;
            tracker.ForeColor = TextPrimary;
            EnableDoubleBuffering(tracker);
            AttachBrutalistBorder(tracker, BorderStrong, 1);
            tracker.Paint += (s, e) =>
            {
                using (Brush b = new SolidBrush(StatusWarning))
                {
                    e.Graphics.FillRectangle(b, 0, 0, 5, tracker.Height);
                }
            };

            if (orderNumber != null)
            {
                orderNumber.AutoSize = false;
                orderNumber.Location = new Point(20, 16);
                orderNumber.Size = new Size(380, 32);
                orderNumber.Font = MonoFont(13f, FontStyle.Bold);
                orderNumber.ForeColor = TextPrimary;
                orderNumber.BackColor = Color.Transparent;
                orderNumber.TextAlign = ContentAlignment.MiddleLeft;
            }

            if (orderDetails != null)
            {
                orderDetails.AutoSize = false;
                orderDetails.Location = new Point(20, 54);
                orderDetails.Size = new Size(380, 82);
                orderDetails.Font = UiFont(10.5f, FontStyle.Regular);
                orderDetails.ForeColor = TextSecondary;
                orderDetails.BackColor = Color.Transparent;
                orderDetails.TextAlign = ContentAlignment.TopLeft;
            }

            if (accept != null)
            {
                StyleButton(accept, ButtonRole.Success, ButtonHeight, "KABUL ET");
                accept.Location = new Point(424, 24);
                accept.Size = new Size(192, ButtonHeight);
            }

            if (reject != null)
            {
                StyleButton(reject, ButtonRole.Danger, ButtonHeight, "REDDET");
                reject.Location = new Point(424, 84);
                reject.Size = new Size(192, ButtonHeight);
            }

            tracker.ResumeLayout(true);
        }

        // --- Yardımcılar ---
        private static T? FindControl<T>(Control root, string name) where T : Control
        {
            Control[] matches = root.Controls.Find(name, true);
            foreach (Control match in matches)
            {
                if (match is T typed) return typed;
            }
            return null;
        }

        private static void EnableDoubleBuffering(Control control)
        {
            try
            {
                PropertyInfo? prop = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
                prop?.SetValue(control, true, null);
            }
            catch
            {
                // Platform veya kontrol desteklemiyorsa sessizce geç
            }
        }

        private static void EnableDoubleBufferingRecursive(Control root)
        {
            EnableDoubleBuffering(root);
            foreach (Control child in root.Controls)
            {
                EnableDoubleBufferingRecursive(child);
            }
        }
    }
}
