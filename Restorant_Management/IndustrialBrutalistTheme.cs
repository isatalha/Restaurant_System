using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Restorant_Management
{
    /// <summary>
    /// Single-module cohesive theme, typography, GDI+ border renderer, and symmetric layout engine
    /// implementing a Dark Industrial Brutalist design system across all WinForms and UserControls.
    /// </summary>
    public static class IndustrialBrutalistTheme
    {
        // =====================================================================
        // 1. EXACT COLOR PALETTE (Dark Industrial Brutalism — No Neon/Phosphor)
        // =====================================================================
        public static readonly Color CanvasBg = ColorTranslator.FromHtml("#111111");
        public static readonly Color SurfacePrimary = ColorTranslator.FromHtml("#1A1A1A");
        public static readonly Color SurfaceSecondary = ColorTranslator.FromHtml("#222222");
        public static readonly Color SurfaceGridAlt = ColorTranslator.FromHtml("#202020");
        public static readonly Color SurfaceHeader = ColorTranslator.FromHtml("#2B2B2B");

        public static readonly Color BorderStandard = ColorTranslator.FromHtml("#3D3D3D");
        public static readonly Color BorderAccent = ColorTranslator.FromHtml("#5E5E5E");

        public static readonly Color TextPrimary = ColorTranslator.FromHtml("#F2F0EB");
        public static readonly Color TextSecondary = ColorTranslator.FromHtml("#9A9790");

        public static readonly Color AccentPrimary = ColorTranslator.FromHtml("#D9381E");
        public static readonly Color AccentPrimaryHover = ColorTranslator.FromHtml("#B82D16");
        public static readonly Color GridSelectedBg = ColorTranslator.FromHtml("#3A201C");

        public static readonly Color SemanticSuccess = ColorTranslator.FromHtml("#2E6F40");
        public static readonly Color SemanticSuccessHover = ColorTranslator.FromHtml("#245832");
        public static readonly Color SemanticWarning = ColorTranslator.FromHtml("#B86B11");
        public static readonly Color SemanticDanger = ColorTranslator.FromHtml("#9E1B1B");
        public static readonly Color SemanticDangerHover = ColorTranslator.FromHtml("#7D1515");

        // =====================================================================
        // 2. STANDARD SCALE CONSTANTS
        // =====================================================================
        public const int ButtonHeight = 40;
        public const int SmallButtonHeight = 32;
        public const int InputHeight = 36;
        public const int OuterPadding = 24;
        public const int ControlGap = 12;
        public const int SectionGap = 20;
        public const int HeaderBarHeight = 48;
        public const int GridHeaderHeight = 40;
        public const int GridRowHeight = 34;

        // =====================================================================
        // 3. TYPOGRAPHY HIERARCHY
        // =====================================================================
        private static readonly string MonoFamilyName = ResolveMonoFamily();

        private static string ResolveMonoFamily()
        {
            foreach (FontFamily family in FontFamily.Families)
            {
                if (string.Equals(family.Name, "Cascadia Mono", StringComparison.OrdinalIgnoreCase))
                    return "Cascadia Mono";
            }
            foreach (FontFamily family in FontFamily.Families)
            {
                if (string.Equals(family.Name, "Consolas", StringComparison.OrdinalIgnoreCase))
                    return "Consolas";
            }
            return FontFamily.GenericMonospace.Name;
        }

        public static Font MonoFont(float size, FontStyle style = FontStyle.Bold)
            => new Font(MonoFamilyName, size, style, GraphicsUnit.Point);

        public static Font SansFont(float size, FontStyle style = FontStyle.Regular)
            => new Font("Segoe UI", size, style, GraphicsUnit.Point);

        // Track applied roots without touching Control.Tag
        private static readonly ConditionalWeakTable<Control, object> AppliedControls = new();

        public enum ButtonRole
        {
            Primary,
            Secondary,
            Success,
            Danger,
            Filter
        }

        // =====================================================================
        // 4. PUBLIC ENTRY POINTS
        // =====================================================================

        /// <summary>
        /// Applies the Dark Industrial Brutalist theme, 48px top header bar, centered symmetric
        /// layout, GDI+ sharp borders, and double-buffering to any Form or UserControl.
        /// Safe to call multiple times (idempotent).
        /// </summary>
        public static void Apply(Control root)
        {
            if (root == null) return;
            if (AppliedControls.TryGetValue(root, out _)) return;
            AppliedControls.Add(root, new object());

            EnableDoubleBuffering(root);

            if (root is Form form)
            {
                ApplyForm(form);
            }
            else if (root is ProductCard card)
            {
                ApplyProductCard(card);
            }
            else if (root is userCart cartItem)
            {
                ApplyUserCart(cartItem);
            }
            else if (root is KitchenOrderTracker tracker)
            {
                ApplyKitchenOrderTracker(tracker);
            }
        }

        // =====================================================================
        // 5. FORM DISPATCHER & SHARED INDUSTRIAL SKELETON
        // =====================================================================
        private static void ApplyForm(Form form)
        {
            form.SuspendLayout();
            form.BackColor = CanvasBg;
            form.ForeColor = TextPrimary;
            form.StartPosition = FormStartPosition.CenterScreen;

            switch (form)
            {
                case loginForm f:
                    BuildLoginLayout(f);
                    break;
                case register f:
                    BuildRegisterLayout(f);
                    break;
                case AuthenticationCode f:
                    BuildAuthCodeLayout(f);
                    break;
                case resetPassword f:
                    BuildResetPasswordLayout(f);
                    break;
                case addProduct f:
                    BuildAddProductLayout(f);
                    break;
                case homeScreen f:
                    BuildHomeScreenLayout(f);
                    break;
                case adminPanel f:
                    BuildAdminPanelLayout(f);
                    break;
                case KitchenForm f:
                    BuildKitchenFormLayout(f);
                    break;
                case WaiterForm f:
                    BuildWaiterFormLayout(f);
                    break;
                default:
                    StyleControlTree(form);
                    break;
            }

            form.ResumeLayout(true);
        }

        /// <summary>
        /// Creates the mandatory 48px industrial top bar with uppercase monospace title on the left,
        /// system/user status badge on the right, and a 2px industrial divider line below.
        /// </summary>
        private static Panel CreateTopHeaderBar(string title, string statusText, Control? rightCustomControl = null)
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = HeaderBarHeight,
                BackColor = SurfaceHeader,
                Padding = new Padding(OuterPadding, 0, OuterPadding, 2),
                Margin = Padding.Empty
            };
            EnableDoubleBuffering(header);

            header.Paint += (s, e) =>
            {
                // 2px industrial bottom divider (#D9381E accent strip + #5E5E5E base line)
                using Pen linePen = new Pen(BorderAccent, 2f);
                int y = header.Height - 1;
                e.Graphics.DrawLine(linePen, 0, y, header.Width, y);

                using Pen accentPen = new Pen(AccentPrimary, 2f);
                e.Graphics.DrawLine(accentPen, 0, y, Math.Min(260, header.Width), y);
            };

            Label lblTitle = new Label
            {
                Text = title.ToUpperInvariant(),
                Font = MonoFont(11f, FontStyle.Bold),
                ForeColor = TextPrimary,
                BackColor = Color.Transparent,
                AutoSize = false,
                Dock = DockStyle.Left,
                Width = 620,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Panel rightHost = new Panel
            {
                Dock = DockStyle.Right,
                Width = 380,
                BackColor = Color.Transparent
            };

            if (rightCustomControl != null)
            {
                rightCustomControl.Parent = rightHost;
                rightCustomControl.AutoSize = false;
                rightCustomControl.Dock = DockStyle.Fill;
                rightCustomControl.Font = MonoFont(9.5f, FontStyle.Bold);
                rightCustomControl.ForeColor = TextPrimary;
                rightCustomControl.BackColor = Color.Transparent;
                if (rightCustomControl is Label lbl)
                {
                    lbl.TextAlign = ContentAlignment.MiddleRight;
                }
            }
            else
            {
                Label lblStatus = new Label
                {
                    Text = statusText.ToUpperInvariant(),
                    Font = MonoFont(9.5f, FontStyle.Bold),
                    ForeColor = TextSecondary,
                    BackColor = Color.Transparent,
                    AutoSize = false,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleRight
                };
                rightHost.Controls.Add(lblStatus);
            }

            header.Controls.Add(lblTitle);
            header.Controls.Add(rightHost);
            return header;
        }

        /// <summary>
        /// Wraps a fixed-width card panel inside a 3x3 TableLayoutPanel so it remains symmetrically
        /// centered horizontally and vertically regardless of window resize or maximize.
        /// </summary>
        private static TableLayoutPanel CreateCenteredStage(Panel cardPanel)
        {
            TableLayoutPanel stage = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = CanvasBg,
                ColumnCount = 3,
                RowCount = 3,
                Padding = new Padding(OuterPadding)
            };
            EnableDoubleBuffering(stage);

            stage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            stage.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            stage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            stage.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            stage.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            stage.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            cardPanel.Anchor = AnchorStyles.None;
            cardPanel.Margin = Padding.Empty;
            stage.Controls.Add(cardPanel, 1, 1);

            return stage;
        }

        private static Panel CreateCardPanel(int width, int minimumHeight)
        {
            Panel card = new Panel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(width, minimumHeight),
                MaximumSize = new Size(width, 0),
                BackColor = SurfacePrimary,
                Padding = new Padding(OuterPadding)
            };
            AttachSharpBorder(card, BorderStandard, 1);
            return card;
        }

        private static Label CreateFieldLabel(string text)
        {
            return new Label
            {
                Text = text.ToUpperInvariant(),
                Font = MonoFont(8.5f, FontStyle.Bold),
                ForeColor = TextSecondary,
                BackColor = Color.Transparent,
                AutoSize = false,
                Height = 18,
                Margin = new Padding(0, 4, 0, 4),
                TextAlign = ContentAlignment.BottomLeft
            };
        }

        private static Label CreateCardHeaderLabel(string title, string subtitle)
        {
            return new Label
            {
                Text = $"{title.ToUpperInvariant()}\r\n{subtitle}",
                Font = MonoFont(10.5f, FontStyle.Bold),
                ForeColor = TextPrimary,
                BackColor = Color.Transparent,
                AutoSize = false,
                Height = 44,
                Margin = new Padding(0, 0, 0, SectionGap / 2),
                TextAlign = ContentAlignment.TopLeft
            };
        }

        private static Panel CreateDividerLine(int width)
        {
            Panel line = new Panel
            {
                Size = new Size(width, 1),
                BackColor = BorderStandard,
                Margin = new Padding(0, 8, 0, 8)
            };
            return line;
        }

        // =====================================================================
        // 6. INDIVIDUAL FORM LAYOUTS (PRESERVING ALL CONTROL INSTANCES & EVENTS)
        // =====================================================================

        private static void BuildLoginLayout(Form form)
        {
            form.Text = "RESTORAN SISTEMI // GIRIS";
            form.ClientSize = new Size(920, 620);
            form.MinimumSize = new Size(760, 560);

            Control? userName = FindControl(form, "userName");
            Control? password = FindControl(form, "password");
            Control? btnLogin = FindControl(form, "login");
            Control? btnRegister = FindControl(form, "register");
            Control? btnReset = FindControl(form, "passwordReset");
            Control? btnGuest = FindControl(form, "btnGuest");

            Panel header = CreateTopHeaderBar("RESTORAN YONETIM // GIRIS TERMINALI", "SISTEM: HAZIR");

            int cardWidth = 440;
            int innerWidth = cardWidth - (OuterPadding * 2);
            Panel card = CreateCardPanel(cardWidth, 100);

            FlowLayoutPanel stack = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(innerWidth, 0),
                MaximumSize = new Size(innerWidth, 0),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = SurfacePrimary,
                Padding = Padding.Empty
            };
            EnableDoubleBuffering(stack);

            Label cardTitle = new Label
            {
                Text = "OPERATOR GIRISI",
                Font = MonoFont(13f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Size = new Size(innerWidth, 26),
                Margin = new Padding(0, 0, 0, 2)
            };
            Label cardSub = new Label
            {
                Text = "Devam etmek icin kimlik bilgilerinizi girin",
                Font = SansFont(9.5f),
                ForeColor = TextSecondary,
                Size = new Size(innerWidth, 22),
                Margin = new Padding(0, 0, 0, ControlGap)
            };
            stack.Controls.Add(cardTitle);
            stack.Controls.Add(cardSub);

            if (userName != null)
            {
                Label lbl = CreateFieldLabel("KULLANICI ADI");
                lbl.Width = innerWidth;
                stack.Controls.Add(lbl);
                stack.Controls.Add(WrapInputControl(userName, innerWidth));
            }

            if (password != null)
            {
                Label lbl = CreateFieldLabel("SIFRE");
                lbl.Width = innerWidth;
                stack.Controls.Add(lbl);
                stack.Controls.Add(WrapInputControl(password, innerWidth));
            }

            Panel spacer = new Panel { Size = new Size(innerWidth, 8), BackColor = Color.Transparent, Margin = Padding.Empty };
            stack.Controls.Add(spacer);

            if (btnLogin is Button bLogin)
            {
                StyleButton(bLogin, ButtonRole.Primary, "GIRIS YAP", innerWidth, ButtonHeight);
                bLogin.Margin = new Padding(0, 0, 0, ControlGap);
                bLogin.Parent = stack;
            }

            // Two-column row for Register and Password Reset
            Panel rowPanel = new Panel
            {
                Size = new Size(innerWidth, ButtonHeight),
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, ControlGap)
            };
            int halfWidth = (innerWidth - ControlGap) / 2;

            if (btnRegister is Button bReg)
            {
                StyleButton(bReg, ButtonRole.Secondary, "KAYIT OL", halfWidth, ButtonHeight);
                bReg.Location = new Point(0, 0);
                bReg.Parent = rowPanel;
            }
            if (btnReset is Button bReset)
            {
                StyleButton(bReset, ButtonRole.Secondary, "SIFREMI UNUTTUM", innerWidth - halfWidth - ControlGap, ButtonHeight);
                bReset.Location = new Point(halfWidth + ControlGap, 0);
                bReset.Parent = rowPanel;
            }
            stack.Controls.Add(rowPanel);

            stack.Controls.Add(CreateDividerLine(innerWidth));

            if (btnGuest is Button bGuest)
            {
                StyleButton(bGuest, ButtonRole.Secondary, "MISAFIR GIRISI", innerWidth, ButtonHeight);
                bGuest.Margin = new Padding(0, 4, 0, 0);
                bGuest.Parent = stack;
            }

            card.Controls.Add(stack);
            TableLayoutPanel stage = CreateCenteredStage(card);

            form.Controls.Clear();
            form.Controls.Add(stage);
            form.Controls.Add(header);
        }

        private static void BuildRegisterLayout(Form form)
        {
            form.Text = "RESTORAN SISTEMI // KAYIT";
            form.ClientSize = new Size(920, 620);
            form.MinimumSize = new Size(760, 540);

            Control? username = FindControl(form, "username");
            Control? password = FindControl(form, "password");
            Control? maill = FindControl(form, "maill");
            Control? access = FindControl(form, "access");
            Control? registerButton = FindControl(form, "registerButton");

            Panel header = CreateTopHeaderBar("KAYIT MODULU // KULLANICI TANIMLAMA", "DOGRULAMA: E-POSTA");

            int cardWidth = 440;
            int innerWidth = cardWidth - (OuterPadding * 2);
            Panel card = CreateCardPanel(cardWidth, 100);

            FlowLayoutPanel stack = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(innerWidth, 0),
                MaximumSize = new Size(innerWidth, 0),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = SurfacePrimary,
                Padding = Padding.Empty
            };
            EnableDoubleBuffering(stack);

            Label cardTitle = new Label
            {
                Text = "YENI KULLANICI KAYDI",
                Font = MonoFont(13f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Size = new Size(innerWidth, 28),
                Margin = new Padding(0, 0, 0, ControlGap)
            };
            stack.Controls.Add(cardTitle);

            if (username != null)
            {
                Label lbl = CreateFieldLabel("KULLANICI ADI");
                lbl.Width = innerWidth;
                stack.Controls.Add(lbl);
                stack.Controls.Add(WrapInputControl(username, innerWidth));
            }
            if (password != null)
            {
                Label lbl = CreateFieldLabel("SIFRE");
                lbl.Width = innerWidth;
                stack.Controls.Add(lbl);
                stack.Controls.Add(WrapInputControl(password, innerWidth));
            }
            if (maill != null)
            {
                Label lbl = CreateFieldLabel("E-POSTA ADRESI");
                lbl.Width = innerWidth;
                stack.Controls.Add(lbl);
                stack.Controls.Add(WrapInputControl(maill, innerWidth));
            }
            if (access != null)
            {
                Label lbl = CreateFieldLabel("YETKI SEVIYESI");
                lbl.Width = innerWidth;
                lbl.Visible = access.Visible;
                access.VisibleChanged += (s, e) => lbl.Visible = access.Visible;
                stack.Controls.Add(lbl);
                stack.Controls.Add(WrapInputControl(access, innerWidth));
            }

            if (registerButton is Button bReg)
            {
                StyleButton(bReg, ButtonRole.Primary, "KAYIT ET", innerWidth, ButtonHeight);
                bReg.Margin = new Padding(0, SectionGap, 0, 0);
                bReg.Parent = stack;
            }

            card.Controls.Add(stack);
            TableLayoutPanel stage = CreateCenteredStage(card);

            form.Controls.Clear();
            form.Controls.Add(stage);
            form.Controls.Add(header);
        }

        private static void BuildAuthCodeLayout(Form form)
        {
            form.Text = "RESTORAN SISTEMI // DOGRULAMA";
            form.ClientSize = new Size(560, 360);
            form.MinimumSize = new Size(500, 320);

            Control? authKey = FindControl(form, "authKey");
            Control? button1 = FindControl(form, "button1");

            Panel header = CreateTopHeaderBar("DOGRULAMA // E-POSTA KODU", "GUVENLIK ONAYI");

            int cardWidth = 380;
            int innerWidth = cardWidth - (OuterPadding * 2);
            Panel card = CreateCardPanel(cardWidth, 100);

            FlowLayoutPanel stack = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(innerWidth, 0),
                MaximumSize = new Size(innerWidth, 0),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = SurfacePrimary,
                Padding = Padding.Empty
            };
            EnableDoubleBuffering(stack);

            Label cardTitle = new Label
            {
                Text = "6 HANELI KODU GIRINIZ",
                Font = MonoFont(12f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Size = new Size(innerWidth, 26),
                Margin = new Padding(0, 0, 0, ControlGap)
            };
            stack.Controls.Add(cardTitle);

            if (authKey != null)
            {
                if (authKey is TextBox tb) tb.TextAlign = HorizontalAlignment.Center;
                stack.Controls.Add(WrapInputControl(authKey, innerWidth));
            }

            if (button1 is Button bVerify)
            {
                StyleButton(bVerify, ButtonRole.Primary, "KODU DOGRULA", innerWidth, ButtonHeight);
                bVerify.Margin = new Padding(0, SectionGap, 0, 0);
                bVerify.Parent = stack;
            }

            card.Controls.Add(stack);
            TableLayoutPanel stage = CreateCenteredStage(card);

            form.Controls.Clear();
            form.Controls.Add(stage);
            form.Controls.Add(header);
        }

        private static void BuildResetPasswordLayout(Form form)
        {
            form.Text = "RESTORAN SISTEMI // SIFRE SIFIRLAMA";
            form.ClientSize = new Size(920, 660);
            form.MinimumSize = new Size(760, 600);

            Control? rstEmail = FindControl(form, "rstEmail");
            Control? btnResetPsw = FindControl(form, "btnResetPsw");
            Control? txtCode = FindControl(form, "txtCode");
            Control? btnCheckCode = FindControl(form, "btnCheckCode");
            Control? txtNewPsw = FindControl(form, "txtNewPsw");
            Control? txtNewPsw2 = FindControl(form, "txtNewPsw2");
            Control? btnChangePsw = FindControl(form, "btnChangePsw");

            Panel header = CreateTopHeaderBar("GUVENLIK // SIFRE SIFIRLAMA", "ADIMLI KURTARMA");

            int cardWidth = 460;
            int innerWidth = cardWidth - (OuterPadding * 2);
            Panel card = CreateCardPanel(cardWidth, 100);

            FlowLayoutPanel stack = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(innerWidth, 0),
                MaximumSize = new Size(innerWidth, 0),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = SurfacePrimary,
                Padding = Padding.Empty
            };
            EnableDoubleBuffering(stack);

            Label cardTitle = new Label
            {
                Text = "SIFRE KURTARMA PROSEDURU",
                Font = MonoFont(12.5f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Size = new Size(innerWidth, 28),
                Margin = new Padding(0, 0, 0, ControlGap)
            };
            stack.Controls.Add(cardTitle);

            if (rstEmail != null)
            {
                Label lbl = CreateFieldLabel("KAYITLI E-POSTA");
                lbl.Width = innerWidth;
                stack.Controls.Add(lbl);
                stack.Controls.Add(WrapInputControl(rstEmail, innerWidth));
            }
            if (btnResetPsw is Button bSend)
            {
                StyleButton(bSend, ButtonRole.Primary, "DOGRULAMA KODU GONDER", innerWidth, ButtonHeight);
                bSend.Margin = new Padding(0, 0, 0, ControlGap);
                bSend.Parent = stack;
            }

            if (txtCode != null)
            {
                stack.Controls.Add(WrapInputControl(txtCode, innerWidth));
            }
            if (btnCheckCode is Button bCheck)
            {
                StyleButton(bCheck, ButtonRole.Secondary, "KODU DOGRULA", innerWidth, ButtonHeight);
                bCheck.Margin = new Padding(0, 0, 0, ControlGap);
                bCheck.Parent = stack;
            }

            if (txtNewPsw != null)
            {
                stack.Controls.Add(WrapInputControl(txtNewPsw, innerWidth));
            }
            if (txtNewPsw2 != null)
            {
                stack.Controls.Add(WrapInputControl(txtNewPsw2, innerWidth));
            }
            if (btnChangePsw is Button bChange)
            {
                StyleButton(bChange, ButtonRole.Primary, "SIFREYI GUNCELLE", innerWidth, ButtonHeight);
                bChange.Margin = new Padding(0, 4, 0, 0);
                bChange.Parent = stack;
            }

            card.Controls.Add(stack);
            TableLayoutPanel stage = CreateCenteredStage(card);

            form.Controls.Clear();
            form.Controls.Add(stage);
            form.Controls.Add(header);
        }

        private static void BuildAddProductLayout(Form form)
        {
            form.Text = "RESTORAN SISTEMI // URUN EKLE";
            form.ClientSize = new Size(920, 620);
            form.MinimumSize = new Size(760, 540);

            Control? foodName = FindControl(form, "foodName");
            Control? foodPrice = FindControl(form, "foodPrice");
            Control? type = FindControl(form, "type");
            Control? textBox1 = FindControl(form, "textBox1");
            Control? addPicture = FindControl(form, "addPicture");
            Control? addProd = FindControl(form, "addProd");

            Panel header = CreateTopHeaderBar("ENVANTER // YENI URUN EKLEME", "KATALOG YONETIMI");

            int cardWidth = 460;
            int innerWidth = cardWidth - (OuterPadding * 2);
            Panel card = CreateCardPanel(cardWidth, 100);

            FlowLayoutPanel stack = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(innerWidth, 0),
                MaximumSize = new Size(innerWidth, 0),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = SurfacePrimary,
                Padding = Padding.Empty
            };
            EnableDoubleBuffering(stack);

            Label cardTitle = new Label
            {
                Text = "URUN KAYIT FORMU",
                Font = MonoFont(13f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Size = new Size(innerWidth, 28),
                Margin = new Padding(0, 0, 0, ControlGap)
            };
            stack.Controls.Add(cardTitle);

            if (foodName != null)
            {
                Label lbl = CreateFieldLabel("URUN ADI");
                lbl.Width = innerWidth;
                stack.Controls.Add(lbl);
                stack.Controls.Add(WrapInputControl(foodName, innerWidth));
            }
            if (foodPrice != null)
            {
                Label lbl = CreateFieldLabel("BIRIM FIYAT (TL)");
                lbl.Width = innerWidth;
                stack.Controls.Add(lbl);
                stack.Controls.Add(WrapInputControl(foodPrice, innerWidth));
            }
            if (type != null)
            {
                Label lbl = CreateFieldLabel("KATEGORI");
                lbl.Width = innerWidth;
                stack.Controls.Add(lbl);
                stack.Controls.Add(WrapInputControl(type, innerWidth));
            }
            if (textBox1 != null)
            {
                Label lbl = CreateFieldLabel("URUN KODU");
                lbl.Width = innerWidth;
                stack.Controls.Add(lbl);
                stack.Controls.Add(WrapInputControl(textBox1, innerWidth));
            }

            Panel actionRow = new Panel
            {
                Size = new Size(innerWidth, ButtonHeight),
                BackColor = Color.Transparent,
                Margin = new Padding(0, SectionGap, 0, 0)
            };
            int halfWidth = (innerWidth - ControlGap) / 2;

            if (addPicture is Button bPic)
            {
                StyleButton(bPic, ButtonRole.Secondary, "GORSEL SEC", halfWidth, ButtonHeight);
                bPic.Location = new Point(0, 0);
                bPic.Parent = actionRow;
            }
            if (addProd is Button bAdd)
            {
                StyleButton(bAdd, ButtonRole.Primary, "URUN EKLE", innerWidth - halfWidth - ControlGap, ButtonHeight);
                bAdd.Location = new Point(halfWidth + ControlGap, 0);
                bAdd.Parent = actionRow;
            }
            stack.Controls.Add(actionRow);

            card.Controls.Add(stack);
            TableLayoutPanel stage = CreateCenteredStage(card);

            form.Controls.Clear();
            form.Controls.Add(stage);
            form.Controls.Add(header);
        }

        private static void BuildHomeScreenLayout(Form form)
        {
            form.Text = "RESTORAN SISTEMI // POS TERMINALI";
            form.ClientSize = new Size(1460, 860);
            form.MinimumSize = new Size(1180, 720);

            Control? products = FindControl(form, "products");
            Control? cart = FindControl(form, "cart");
            Control? addProduct = FindControl(form, "addProduct");
            Control? adminPanel = FindControl(form, "adminPanel");
            Control? btnConfirmOrder = FindControl(form, "btnConfirmOrder");
            Control? lblTotPrice = FindControl(form, "lblTotPrice");
            Control? label1 = FindControl(form, "label1");
            Control? lblUser = FindControl(form, "lblUser");
            Control? tableNo = FindControl(form, "tableNo");
            Control? getAll = FindControl(form, "getAll");
            Control? getFoods = FindControl(form, "getFoods");
            Control? getDeserts = FindControl(form, "getDeserts");
            Control? getBvg = FindControl(form, "getBvg");

            Panel header = CreateTopHeaderBar("POS TERMINALI // SIPARIS & KASA", "", lblUser);

            // Outer symmetric workspace container (24px outer padding)
            Panel workspace = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CanvasBg,
                Padding = new Padding(OuterPadding)
            };
            EnableDoubleBuffering(workspace);

            // Split grid: Left (Catalog) + Spacer (20px) + Right (Cart & Checkout, 424px)
            TableLayoutPanel mainGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = CanvasBg,
                ColumnCount = 3,
                RowCount = 1,
                Margin = Padding.Empty
            };
            EnableDoubleBuffering(mainGrid);
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, SectionGap));
            mainGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 444f));
            mainGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // -----------------------------------------------------------------
            // LEFT COLUMN: Category Filter Bar + Product Catalog Grid
            // -----------------------------------------------------------------
            TableLayoutPanel leftCol = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = CanvasBg,
                ColumnCount = 1,
                RowCount = 3,
                Margin = Padding.Empty
            };
            EnableDoubleBuffering(leftCol);
            leftCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            leftCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 66f));
            leftCol.RowStyles.Add(new RowStyle(SizeType.Absolute, ControlGap));
            leftCol.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel filterBar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfacePrimary,
                Padding = new Padding(ControlGap)
            };
            AttachSharpBorder(filterBar, BorderStandard, 1);

            TableLayoutPanel filterRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = SurfacePrimary,
                Margin = Padding.Empty
            };
            for (int i = 0; i < 4; i++)
                filterRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            filterRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Button?[] filterButtons = new Button?[]
            {
                getAll as Button,
                getFoods as Button,
                getDeserts as Button,
                getBvg as Button
            };
            string[] filterTitles = { "HEPSI", "YEMEKLER", "TATLILAR", "ICECEKLER" };

            for (int i = 0; i < filterButtons.Length; i++)
            {
                Button? btn = filterButtons[i];
                if (btn == null) continue;

                StyleButton(btn, ButtonRole.Filter, filterTitles[i], 140, ButtonHeight);
                btn.Dock = DockStyle.Fill;
                btn.Margin = new Padding(i == 0 ? 0 : 6, 0, i == 3 ? 0 : 6, 0);
                btn.Parent = null;
                filterRow.Controls.Add(btn, i, 0);

                // Visual active filter indicator (non-destructive)
                btn.Click += (s, e) => SetActiveFilterButton(filterButtons, btn);
            }
            SetActiveFilterButton(filterButtons, getAll as Button);

            filterBar.Controls.Add(filterRow);
            leftCol.Controls.Add(filterBar, 0, 0);

            Panel catalogHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfacePrimary,
                Padding = new Padding(ControlGap)
            };
            AttachSharpBorder(catalogHost, BorderStandard, 1);

            if (products is FlowLayoutPanel flpProducts)
            {
                flpProducts.BackColor = SurfacePrimary;
                flpProducts.Dock = DockStyle.Fill;
                flpProducts.AutoScroll = true;
                flpProducts.Padding = new Padding(4);
                flpProducts.Parent = catalogHost;
                EnableDoubleBuffering(flpProducts);
            }
            leftCol.Controls.Add(catalogHost, 0, 2);

            // -----------------------------------------------------------------
            // RIGHT COLUMN: Active Cart + Checkout + Admin Tools
            // -----------------------------------------------------------------
            Panel rightCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfacePrimary,
                Padding = new Padding(16)
            };
            AttachSharpBorder(rightCard, BorderStandard, 1);

            TableLayoutPanel rightStack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfacePrimary,
                ColumnCount = 1,
                RowCount = 4,
                Margin = Padding.Empty
            };
            EnableDoubleBuffering(rightStack);
            rightStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f)); // Cart Title
            rightStack.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // Cart items
            rightStack.RowStyles.Add(new RowStyle(SizeType.Absolute, 128f)); // Table + Total + Confirm
            rightStack.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Admin buttons

            Label cartTitle = new Label
            {
                Text = "AKTIF SIPARIS SEPETI",
                Font = MonoFont(10.5f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            rightStack.Controls.Add(cartTitle, 0, 0);

            Panel cartBorderHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CanvasBg,
                Padding = new Padding(6),
                Margin = new Padding(0, 6, 0, ControlGap)
            };
            AttachSharpBorder(cartBorderHost, BorderStandard, 1);

            if (cart is FlowLayoutPanel flpCart)
            {
                flpCart.BackColor = CanvasBg;
                flpCart.Dock = DockStyle.Fill;
                flpCart.AutoScroll = true;
                flpCart.FlowDirection = FlowDirection.TopDown;
                flpCart.WrapContents = false;
                flpCart.Parent = cartBorderHost;
                EnableDoubleBuffering(flpCart);
            }
            rightStack.Controls.Add(cartBorderHost, 0, 1);

            // Checkout block
            Panel checkoutPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfaceSecondary,
                Padding = new Padding(ControlGap),
                Margin = new Padding(0, 0, 0, ControlGap)
            };
            AttachSharpBorder(checkoutPanel, BorderAccent, 1);

            TableLayoutPanel checkoutGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfaceSecondary,
                ColumnCount = 2,
                RowCount = 3,
                Margin = Padding.Empty
            };
            checkoutGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108f));
            checkoutGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            checkoutGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 18f));
            checkoutGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
            checkoutGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, ButtonHeight));

            Label lblMasa = new Label
            {
                Text = "MASA NO",
                Font = MonoFont(8.5f, FontStyle.Bold),
                ForeColor = TextSecondary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft
            };
            checkoutGrid.Controls.Add(lblMasa, 0, 0);

            if (tableNo != null)
            {
                Panel tableWrap = WrapInputControl(tableNo, 96);
                tableWrap.Margin = new Padding(0, 2, 0, 0);
                checkoutGrid.Controls.Add(tableWrap, 0, 1);
            }

            if (label1 is Label lblTutarCaption)
            {
                lblTutarCaption.AutoSize = false;
                lblTutarCaption.Text = "TOPLAM TUTAR";
                lblTutarCaption.Font = MonoFont(8.5f, FontStyle.Bold);
                lblTutarCaption.ForeColor = TextSecondary;
                lblTutarCaption.BackColor = Color.Transparent;
                lblTutarCaption.TextAlign = ContentAlignment.BottomRight;
                lblTutarCaption.Dock = DockStyle.Fill;
                lblTutarCaption.Parent = null;
                checkoutGrid.Controls.Add(lblTutarCaption, 1, 0);
            }

            if (lblTotPrice is Label lblPrice)
            {
                lblPrice.AutoSize = false;
                lblPrice.Font = MonoFont(14.5f, FontStyle.Bold);
                lblPrice.ForeColor = TextPrimary;
                lblPrice.BackColor = Color.Transparent;
                lblPrice.TextAlign = ContentAlignment.MiddleRight;
                lblPrice.Dock = DockStyle.Fill;
                lblPrice.Parent = null;
                checkoutGrid.Controls.Add(lblPrice, 1, 1);
            }

            if (btnConfirmOrder is Button bConfirm)
            {
                StyleButton(bConfirm, ButtonRole.Primary, "SIPARISI GONDER", 364, ButtonHeight);
                bConfirm.Dock = DockStyle.Fill;
                bConfirm.Margin = Padding.Empty;
                bConfirm.Parent = null;
                checkoutGrid.Controls.Add(bConfirm, 0, 2);
                checkoutGrid.SetColumnSpan(bConfirm, 2);
            }

            checkoutPanel.Controls.Add(checkoutGrid);
            rightStack.Controls.Add(checkoutPanel, 0, 2);

            // Admin buttons bar (collapses cleanly when hidden for non-admin roles)
            TableLayoutPanel adminRow = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = SurfacePrimary,
                Margin = Padding.Empty
            };
            adminRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            adminRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            adminRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            void SyncAdminRowVisibility()
            {
                bool anyVisible = (addProduct?.Visible ?? false) || (adminPanel?.Visible ?? false);
                adminRow.Visible = anyVisible;
                checkoutPanel.Margin = new Padding(0, 0, 0, anyVisible ? ControlGap : 0);
            }

            if (addProduct is Button bAddProd)
            {
                StyleButton(bAddProd, ButtonRole.Secondary, "URUN EKLE", 180, ButtonHeight);
                bAddProd.Dock = DockStyle.Fill;
                bAddProd.Margin = new Padding(0, 0, 6, 0);
                bAddProd.Parent = null;
                bAddProd.VisibleChanged += (s, e) => SyncAdminRowVisibility();
                adminRow.Controls.Add(bAddProd, 0, 0);
            }
            if (adminPanel is Button bAdmin)
            {
                StyleButton(bAdmin, ButtonRole.Secondary, "YONETIM PANELI", 180, ButtonHeight);
                bAdmin.Dock = DockStyle.Fill;
                bAdmin.Margin = new Padding(6, 0, 0, 0);
                bAdmin.Parent = null;
                bAdmin.VisibleChanged += (s, e) => SyncAdminRowVisibility();
                adminRow.Controls.Add(bAdmin, 1, 0);
            }
            SyncAdminRowVisibility();
            rightStack.Controls.Add(adminRow, 0, 3);

            rightCard.Controls.Add(rightStack);

            mainGrid.Controls.Add(leftCol, 0, 0);
            mainGrid.Controls.Add(rightCard, 2, 0);

            workspace.Controls.Add(mainGrid);

            form.Controls.Clear();
            form.Controls.Add(workspace);
            form.Controls.Add(header);
        }

        private static void BuildAdminPanelLayout(Form form)
        {
            form.Text = "RESTORAN SISTEMI // YONETIM PANELI";
            form.ClientSize = new Size(1280, 760);
            form.MinimumSize = new Size(980, 620);

            Control? salesDetails = FindControl(form, "salesDetails");
            Control? refreshData = FindControl(form, "refreshData");
            Control? totalRevenueLabel = FindControl(form, "totalRevenueLabel");
            Control? addUser = FindControl(form, "addUser");

            Panel header = CreateTopHeaderBar("YONETIM PANELI // SATIS & RAPORLAMA", "YETKILI ERISIM");

            Panel workspace = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CanvasBg,
                Padding = new Padding(OuterPadding)
            };
            EnableDoubleBuffering(workspace);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = CanvasBg,
                ColumnCount = 1,
                RowCount = 3,
                Margin = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, SectionGap));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel topBar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfacePrimary,
                Padding = new Padding(16)
            };
            AttachSharpBorder(topBar, BorderStandard, 1);

            if (totalRevenueLabel is Label lblRev)
            {
                lblRev.AutoSize = false;
                lblRev.Font = MonoFont(13.5f, FontStyle.Bold);
                lblRev.ForeColor = TextPrimary;
                lblRev.BackColor = Color.Transparent;
                lblRev.Dock = DockStyle.Left;
                lblRev.Width = 520;
                lblRev.TextAlign = ContentAlignment.MiddleLeft;
                lblRev.Parent = topBar;
            }

            FlowLayoutPanel rightActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = Padding.Empty
            };
            if (refreshData is Button bRefresh)
            {
                StyleButton(bRefresh, ButtonRole.Secondary, "VERILERI YENILE", 180, ButtonHeight);
                bRefresh.Margin = new Padding(0, 0, ControlGap, 0);
                bRefresh.Parent = rightActions;
            }
            if (addUser is Button bAddUser)
            {
                StyleButton(bAddUser, ButtonRole.Primary, "KULLANICI EKLE", 180, ButtonHeight);
                bAddUser.Margin = Padding.Empty;
                bAddUser.Parent = rightActions;
            }
            topBar.Controls.Add(rightActions);
            layout.Controls.Add(topBar, 0, 0);

            Panel gridHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfacePrimary,
                Padding = new Padding(1)
            };
            AttachSharpBorder(gridHost, BorderStandard, 1);

            if (salesDetails is DataGridView dgv)
            {
                StyleDataGridView(dgv);
                dgv.Dock = DockStyle.Fill;
                dgv.Parent = gridHost;
            }
            layout.Controls.Add(gridHost, 0, 2);

            workspace.Controls.Add(layout);

            form.Controls.Clear();
            form.Controls.Add(workspace);
            form.Controls.Add(header);
        }

        private static void BuildKitchenFormLayout(Form form)
        {
            form.Text = "RESTORAN SISTEMI // MUTFAK EKRANI";
            form.ClientSize = new Size(1280, 760);
            form.MinimumSize = new Size(920, 600);

            Control? flowKitchen = FindControl(form, "flowKitchen");
            Panel header = CreateTopHeaderBar("MUTFAK EKRANI // HAZIRLIK KUYRUGU", "CANLI AKIS");

            Panel workspace = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CanvasBg,
                Padding = new Padding(OuterPadding)
            };
            EnableDoubleBuffering(workspace);

            Panel container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfacePrimary,
                Padding = new Padding(16)
            };
            AttachSharpBorder(container, BorderStandard, 1);

            Label lblSection = new Label
            {
                Text = "AKTIF MUTFAK KALEMLERI",
                Font = MonoFont(10.5f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft
            };

            if (flowKitchen is FlowLayoutPanel flp)
            {
                flp.BackColor = CanvasBg;
                flp.Dock = DockStyle.Fill;
                flp.AutoScroll = true;
                flp.Padding = new Padding(ControlGap);
                flp.Parent = container;
                EnableDoubleBuffering(flp);
            }

            container.Controls.Add(lblSection);
            workspace.Controls.Add(container);

            form.Controls.Clear();
            form.Controls.Add(workspace);
            form.Controls.Add(header);
        }

        private static void BuildWaiterFormLayout(Form form)
        {
            form.Text = "RESTORAN SISTEMI // GARSON TERMINALI";
            form.ClientSize = new Size(1280, 760);
            form.MinimumSize = new Size(920, 600);

            Control? flwActiveOrders = FindControl(form, "flwActiveOrders");
            Panel header = CreateTopHeaderBar("GARSON TERMINALI // AKTIF SERVISLER", "SERVIS TAKIP");

            Panel workspace = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CanvasBg,
                Padding = new Padding(OuterPadding)
            };
            EnableDoubleBuffering(workspace);

            Panel container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfacePrimary,
                Padding = new Padding(16)
            };
            AttachSharpBorder(container, BorderStandard, 1);

            Label lblSection = new Label
            {
                Text = "BEKLEYEN & AKTIF SIPARISLER",
                Font = MonoFont(10.5f, FontStyle.Bold),
                ForeColor = TextPrimary,
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft
            };

            if (flwActiveOrders is FlowLayoutPanel flp)
            {
                flp.BackColor = CanvasBg;
                flp.Dock = DockStyle.Fill;
                flp.AutoScroll = true;
                flp.Padding = new Padding(ControlGap);
                flp.Parent = container;
                EnableDoubleBuffering(flp);
            }

            container.Controls.Add(lblSection);
            workspace.Controls.Add(container);

            form.Controls.Clear();
            form.Controls.Add(workspace);
            form.Controls.Add(header);
        }

        // =====================================================================
        // 7. USER CONTROLS (ProductCard, userCart, KitchenOrderTracker)
        // =====================================================================

        private static void ApplyProductCard(ProductCard card)
        {
            card.SuspendLayout();
            card.Size = new Size(228, 296);
            card.BackColor = SurfaceSecondary;
            card.ForeColor = TextPrimary;
            AttachSharpBorder(card, BorderStandard, 1);

            Control? pic = FindControl(card, "productPicture");
            Control? lblName = FindControl(card, "lblName");
            Control? lblPrice = FindControl(card, "lblPrice");
            Control? btnAdd = FindControl(card, "btnAdd");

            if (pic is PictureBox pb)
            {
                pb.Location = new Point(12, 12);
                pb.Size = new Size(204, 134);
                pb.BackColor = CanvasBg;
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                AttachSharpBorder(pb, BorderStandard, 1);
            }

            if (lblName is Label nameLbl)
            {
                nameLbl.AutoSize = false;
                nameLbl.Location = new Point(12, 154);
                nameLbl.Size = new Size(204, 46);
                nameLbl.Font = SansFont(10.5f, FontStyle.Bold);
                nameLbl.ForeColor = TextPrimary;
                nameLbl.BackColor = Color.Transparent;
                nameLbl.TextAlign = ContentAlignment.MiddleCenter;
            }

            if (lblPrice is Label priceLbl)
            {
                priceLbl.AutoSize = false;
                priceLbl.Location = new Point(12, 204);
                priceLbl.Size = new Size(204, 30);
                priceLbl.Font = MonoFont(12.5f, FontStyle.Bold);
                priceLbl.ForeColor = TextPrimary;
                priceLbl.BackColor = SurfaceHeader;
                priceLbl.TextAlign = ContentAlignment.MiddleCenter;
                AttachSharpBorder(priceLbl, BorderStandard, 1);
            }

            if (btnAdd is Button bAdd)
            {
                StyleButton(bAdd, ButtonRole.Primary, "SEPETE EKLE", 204, ButtonHeight);
                bAdd.Location = new Point(12, 244);
            }

            card.ResumeLayout(true);
        }

        private static void ApplyUserCart(userCart item)
        {
            item.SuspendLayout();
            item.Size = new Size(376, 72);
            item.BackColor = SurfaceSecondary;
            item.ForeColor = TextPrimary;
            AttachSharpBorder(item, BorderStandard, 1);

            Control? pic = FindControl(item, "pictureShow");
            Control? lblName = FindControl(item, "lblName");
            Control? btnPlus = FindControl(item, "btnPlus");
            Control? btnMinus = FindControl(item, "btnMinus");
            Control? lblQty = FindControl(item, "lblQuantitiy");
            Control? lblPrice = FindControl(item, "lblPrice");

            if (pic is PictureBox pb)
            {
                pb.Location = new Point(10, 12);
                pb.Size = new Size(48, 48);
                pb.BackColor = CanvasBg;
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            if (lblName is Label nameLbl)
            {
                nameLbl.AutoSize = false;
                nameLbl.Location = new Point(66, 8);
                nameLbl.Size = new Size(116, 56);
                nameLbl.Font = SansFont(9.5f, FontStyle.Bold);
                nameLbl.ForeColor = TextPrimary;
                nameLbl.BackColor = Color.Transparent;
                nameLbl.TextAlign = ContentAlignment.MiddleLeft;
                nameLbl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }

            // Right-aligned cluster: [-] [Qty] [+] [Price]
            if (btnMinus is Button bMinus)
            {
                StyleButton(bMinus, ButtonRole.Secondary, "-", SmallButtonHeight, SmallButtonHeight);
                bMinus.Location = new Point(188, 20);
                bMinus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            if (lblQty is Label qtyLbl)
            {
                qtyLbl.AutoSize = false;
                qtyLbl.Location = new Point(222, 20);
                qtyLbl.Size = new Size(30, SmallButtonHeight);
                qtyLbl.Font = MonoFont(9.5f, FontStyle.Bold);
                qtyLbl.ForeColor = TextPrimary;
                qtyLbl.BackColor = Color.Transparent;
                qtyLbl.TextAlign = ContentAlignment.MiddleCenter;
                qtyLbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            if (btnPlus is Button bPlus)
            {
                StyleButton(bPlus, ButtonRole.Secondary, "+", SmallButtonHeight, SmallButtonHeight);
                bPlus.Location = new Point(254, 20);
                bPlus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            if (lblPrice is Label priceLbl)
            {
                priceLbl.AutoSize = false;
                priceLbl.Location = new Point(290, 20);
                priceLbl.Size = new Size(78, SmallButtonHeight);
                priceLbl.Font = MonoFont(9f, FontStyle.Bold);
                priceLbl.ForeColor = AccentPrimary;
                priceLbl.BackColor = Color.Transparent;
                priceLbl.TextAlign = ContentAlignment.MiddleRight;
                priceLbl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            item.ResumeLayout(true);
        }

        private static void ApplyKitchenOrderTracker(KitchenOrderTracker tracker)
        {
            tracker.SuspendLayout();
            tracker.Size = new Size(640, 168);
            tracker.BackColor = SurfaceSecondary;
            tracker.ForeColor = TextPrimary;

            tracker.Paint += (s, e) =>
            {
                using Pen borderPen = new Pen(BorderStandard, 1f);
                e.Graphics.DrawRectangle(borderPen, 0, 0, tracker.Width - 1, tracker.Height - 1);
                using SolidBrush statusBrush = new SolidBrush(SemanticWarning);
                e.Graphics.FillRectangle(statusBrush, 0, 0, 4, tracker.Height);
            };

            Control? orderNumber = FindControl(tracker, "orderNumber");
            Control? orderDetails = FindControl(tracker, "orderDetails");
            Control? accept = FindControl(tracker, "accept");
            Control? reject = FindControl(tracker, "reject");

            if (orderNumber is Label lblNum)
            {
                lblNum.AutoSize = false;
                lblNum.Location = new Point(20, 16);
                lblNum.Size = new Size(420, 32);
                lblNum.Font = MonoFont(13f, FontStyle.Bold);
                lblNum.ForeColor = TextPrimary;
                lblNum.BackColor = Color.Transparent;
                lblNum.TextAlign = ContentAlignment.MiddleLeft;
                lblNum.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            }

            if (orderDetails is Label lblDet)
            {
                lblDet.AutoSize = false;
                lblDet.Location = new Point(20, 56);
                lblDet.Size = new Size(420, 96);
                lblDet.Font = SansFont(10.5f, FontStyle.Regular);
                lblDet.ForeColor = TextSecondary;
                lblDet.BackColor = Color.Transparent;
                lblDet.TextAlign = ContentAlignment.TopLeft;
                lblDet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }

            if (accept is Button bAcc)
            {
                StyleButton(bAcc, ButtonRole.Success, "KABUL ET", 168, ButtonHeight);
                bAcc.Location = new Point(452, 36);
                bAcc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            if (reject is Button bRej)
            {
                StyleButton(bRej, ButtonRole.Danger, "REDDET", 168, ButtonHeight);
                bRej.Location = new Point(452, 92);
                bRej.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            tracker.ResumeLayout(true);
        }

        // =====================================================================
        // 8. CONTROL STYLING ENGINE (Buttons, Inputs, DataGridView, Borders)
        // =====================================================================

        public static void StyleButton(Button btn, ButtonRole role, string? text = null, int? width = null, int? height = null)
        {
            if (text != null) btn.Text = text.ToUpperInvariant();
            if (width.HasValue && height.HasValue) btn.Size = new Size(width.Value, height.Value);
            else if (height.HasValue) btn.Height = height.Value;

            btn.FlatStyle = FlatStyle.Flat;
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;
            btn.Font = MonoFont(9.5f, FontStyle.Bold);
            btn.ForeColor = TextPrimary;

            switch (role)
            {
                case ButtonRole.Primary:
                    btn.BackColor = AccentPrimary;
                    btn.FlatAppearance.BorderSize = 2;
                    btn.FlatAppearance.BorderColor = AccentPrimary;
                    btn.FlatAppearance.MouseOverBackColor = AccentPrimaryHover;
                    btn.FlatAppearance.MouseDownBackColor = AccentPrimaryHover;
                    break;

                case ButtonRole.Success:
                    btn.BackColor = SemanticSuccess;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = SemanticSuccess;
                    btn.FlatAppearance.MouseOverBackColor = SemanticSuccessHover;
                    btn.FlatAppearance.MouseDownBackColor = SemanticSuccessHover;
                    break;

                case ButtonRole.Danger:
                    btn.BackColor = SemanticDanger;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = SemanticDanger;
                    btn.FlatAppearance.MouseOverBackColor = SemanticDangerHover;
                    btn.FlatAppearance.MouseDownBackColor = SemanticDangerHover;
                    break;

                case ButtonRole.Filter:
                case ButtonRole.Secondary:
                default:
                    btn.BackColor = SurfaceSecondary;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = BorderAccent;
                    btn.FlatAppearance.MouseOverBackColor = SurfaceHeader;
                    btn.FlatAppearance.MouseDownBackColor = SurfaceHeader;
                    break;
            }
        }

        private static void SetActiveFilterButton(Button?[] allButtons, Button? active)
        {
            foreach (Button? btn in allButtons)
            {
                if (btn == null) continue;
                bool isActive = ReferenceEquals(btn, active);
                btn.BackColor = isActive ? AccentPrimary : SurfaceSecondary;
                btn.FlatAppearance.BorderSize = isActive ? 2 : 1;
                btn.FlatAppearance.BorderColor = isActive ? AccentPrimary : BorderAccent;
                btn.FlatAppearance.MouseOverBackColor = isActive ? AccentPrimaryHover : SurfaceHeader;
            }
        }

        /// <summary>
        /// Hosts a TextBox, ComboBox, or NumericUpDown inside a crisp 36px industrial frame
        /// that switches border color to #D9381E on focus and mirrors Visible state automatically.
        /// </summary>
        private static Panel WrapInputControl(Control input, int width)
        {
            Panel host = new Panel
            {
                Size = new Size(width, InputHeight),
                BackColor = SurfaceSecondary,
                Margin = new Padding(0, 0, 0, ControlGap),
                Visible = input.Visible
            };
            EnableDoubleBuffering(host);

            bool isFocused = false;
            host.Paint += (s, e) =>
            {
                Color borderColor = isFocused ? AccentPrimary : BorderStandard;
                int thickness = isFocused ? 2 : 1;
                using Pen pen = new Pen(borderColor, thickness);
                if (thickness == 1)
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, host.Width - 1, host.Height - 1);
                }
                else
                {
                    e.Graphics.DrawRectangle(pen, 1, 1, host.Width - 2, host.Height - 2);
                }
            };

            input.VisibleChanged += (s, e) => host.Visible = input.Visible;
            input.Enter += (s, e) => { isFocused = true; host.Invalidate(); };
            input.Leave += (s, e) => { isFocused = false; host.Invalidate(); };

            if (input is TextBox tb)
            {
                tb.BorderStyle = BorderStyle.None;
                tb.BackColor = SurfaceSecondary;
                tb.ForeColor = TextPrimary;
                tb.Font = SansFont(10.5f, FontStyle.Regular);
                tb.Parent = host;
                tb.Width = width - 20;
                tb.Location = new Point(10, Math.Max(4, (InputHeight - tb.PreferredHeight) / 2));
                tb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            }
            else if (input is ComboBox cb)
            {
                cb.FlatStyle = FlatStyle.Flat;
                cb.BackColor = SurfaceSecondary;
                cb.ForeColor = TextPrimary;
                cb.Font = SansFont(10.5f, FontStyle.Regular);
                cb.Parent = host;
                cb.Width = width - 8;
                cb.Location = new Point(4, Math.Max(3, (InputHeight - cb.Height) / 2));
                cb.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            }
            else if (input is NumericUpDown num)
            {
                num.BorderStyle = BorderStyle.None;
                num.BackColor = SurfaceSecondary;
                num.ForeColor = TextPrimary;
                num.Font = MonoFont(11f, FontStyle.Bold);
                num.TextAlign = HorizontalAlignment.Center;
                num.Parent = host;
                num.Width = width - 12;
                num.Location = new Point(6, Math.Max(4, (InputHeight - num.Height) / 2));
                num.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            }
            else
            {
                input.BackColor = SurfaceSecondary;
                input.ForeColor = TextPrimary;
                input.Parent = host;
                input.Location = new Point(6, 4);
                input.Width = width - 12;
            }

            return host;
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            EnableDoubleBuffering(dgv);
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.GridColor = BorderStandard;
            dgv.BackgroundColor = SurfacePrimary;

            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = GridHeaderHeight;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SurfaceHeader,
                ForeColor = TextPrimary,
                SelectionBackColor = SurfaceHeader,
                SelectionForeColor = TextPrimary,
                Font = MonoFont(9.5f, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 8, 0)
            };

            dgv.RowTemplate.Height = GridRowHeight;
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SurfacePrimary,
                ForeColor = TextPrimary,
                SelectionBackColor = GridSelectedBg,
                SelectionForeColor = TextPrimary,
                Font = SansFont(10f, FontStyle.Regular),
                Padding = new Padding(8, 0, 8, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SurfaceGridAlt,
                ForeColor = TextPrimary,
                SelectionBackColor = GridSelectedBg,
                SelectionForeColor = TextPrimary,
                Font = SansFont(10f, FontStyle.Regular),
                Padding = new Padding(8, 0, 8, 0)
            };

            // Paint a sharp 3px #D9381E left accent stripe on the selected row
            dgv.RowPostPaint += (s, e) =>
            {
                if ((e.State & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected)
                {
                    using SolidBrush barBrush = new SolidBrush(AccentPrimary);
                    e.Graphics.FillRectangle(barBrush, e.RowBounds.Left, e.RowBounds.Top, 3, e.RowBounds.Height - 1);
                }
            };
        }

        private static void StyleControlTree(Control root)
        {
            foreach (Control ctrl in root.Controls)
            {
                EnableDoubleBuffering(ctrl);
                if (ctrl is Button btn) StyleButton(btn, ButtonRole.Secondary);
                else if (ctrl is DataGridView dgv) StyleDataGridView(dgv);
                else if (ctrl is Panel || ctrl is GroupBox || ctrl is FlowLayoutPanel)
                {
                    ctrl.BackColor = SurfacePrimary;
                    ctrl.ForeColor = TextPrimary;
                }
                if (ctrl.HasChildren) StyleControlTree(ctrl);
            }
        }

        // =====================================================================
        // 9. HELPERS (GDI+ Borders, DoubleBuffering, Recursive Control Finder)
        // =====================================================================

        private static void AttachSharpBorder(Control control, Color color, int thickness)
        {
            EnableDoubleBuffering(control);
            control.Resize += (s, e) => control.Invalidate();
            control.Paint += (s, e) =>
            {
                using Pen pen = new Pen(color, thickness);
                if (thickness == 1)
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, control.Width - 1, control.Height - 1);
                }
                else
                {
                    e.Graphics.DrawRectangle(pen, 1, 1, control.Width - 2, control.Height - 2);
                }
            };
        }

        private static void EnableDoubleBuffering(Control control)
        {
            try
            {
                PropertyInfo? prop = typeof(Control).GetProperty(
                    "DoubleBuffered",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                prop?.SetValue(control, true, null);
            }
            catch
            {
                // Ignore if restricted on specialized native handles
            }
        }

        private static Control? FindControl(Control root, string name)
        {
            if (string.Equals(root.Name, name, StringComparison.Ordinal))
                return root;

            foreach (Control child in root.Controls)
            {
                Control? found = FindControl(child, name);
                if (found != null) return found;
            }
            return null;
        }
    }
}
