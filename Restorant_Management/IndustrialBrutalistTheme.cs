using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Restorant_Management
{
    internal static class IndustrialBrutalistTheme
    {
        // Açık Endüstriyel Brütalizm Renk Paleti (Fosforsuz)
        public static readonly Color CanvasBg = ColorTranslator.FromHtml("#F4F2ED");
        public static readonly Color SurfaceWhite = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color SurfaceStone = ColorTranslator.FromHtml("#EAE6DF");
        public static readonly Color SecondaryBtnBg = ColorTranslator.FromHtml("#E2DDD5");
        public static readonly Color SecondaryBtnHover = ColorTranslator.FromHtml("#D5CFC5");
        public static readonly Color BorderDark = ColorTranslator.FromHtml("#1A1A1A");
        public static readonly Color GridLine = ColorTranslator.FromHtml("#C5C0B6");
        public static readonly Color TextPrimary = ColorTranslator.FromHtml("#141414");
        public static readonly Color TextSecondary = ColorTranslator.FromHtml("#57544E");
        public static readonly Color PrimaryAccent = ColorTranslator.FromHtml("#D9381E");
        public static readonly Color PrimaryHover = ColorTranslator.FromHtml("#B52B15");
        public static readonly Color DangerBg = ColorTranslator.FromHtml("#A61C1C");
        public static readonly Color DangerHover = ColorTranslator.FromHtml("#871515");
        public static readonly Color RowSelectedBg = ColorTranslator.FromHtml("#FDECE8");
        public static readonly Color RowAltBg = ColorTranslator.FromHtml("#FAF9F6");

        // Tipografi
        public static readonly Font HeaderFont = new Font("Consolas", 12.5F, FontStyle.Bold);
        public static readonly Font SubHeaderFont = new Font("Consolas", 10.5F, FontStyle.Bold);
        public static readonly Font NumericFont = new Font("Consolas", 10.5F, FontStyle.Bold);
        public static readonly Font NumericLargeFont = new Font("Consolas", 13.5F, FontStyle.Bold);
        public static readonly Font ButtonFont = new Font("Consolas", 10F, FontStyle.Bold);
        public static readonly Font SmallButtonFont = new Font("Consolas", 9.5F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font BodyBoldFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font InputFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);

        private sealed class ThemeAttachment
        {
            public bool Initialized;
            public int HeaderHeight;
            public Rectangle BaseUnionBounds;
            public Dictionary<Control, Rectangle>? BaseBounds;
            public bool IsUpdatingLayout;
        }

        private static readonly ConditionalWeakTable<Control, ThemeAttachment> _attached =
            new ConditionalWeakTable<Control, ThemeAttachment>();

        private static readonly HashSet<string> PrimaryButtonNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "login",
            "btnConfirmOrder",
            "registerButton",
            "addProd",
            "btnChangePsw",
            "accept",
            "button1"
        };

        private static readonly HashSet<string> DangerButtonNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "reject"
        };

        public static void Apply(Control root)
        {
            if (root == null)
            {
                return;
            }

            EnableDoubleBuffering(root);

            if (root is Form form)
            {
                StyleForm(form);
            }
            else if (root is UserControl uc)
            {
                StyleUserControl(uc);
            }

            ApplyToChildren(root);
            AttachContainerPaint(root);
        }

        private static void StyleForm(Form form)
        {
            form.BackColor = CanvasBg;
            form.ForeColor = TextPrimary;
            form.StartPosition = FormStartPosition.CenterScreen;
            EnableDoubleBuffering(form);
        }

        private static void StyleUserControl(UserControl uc)
        {
            uc.BackColor = SurfaceWhite;
            uc.ForeColor = TextPrimary;
            EnableDoubleBuffering(uc);
        }

        private static void ApplyToChildren(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                EnableDoubleBuffering(ctrl);

                switch (ctrl)
                {
                    case TextBox tb:
                        StyleTextBox(tb, parent);
                        break;
                    case ComboBox cb:
                        StyleComboBox(cb, parent);
                        break;
                    case NumericUpDown nud:
                        StyleNumericUpDown(nud, parent);
                        break;
                    case Button btn:
                        StyleButton(btn);
                        break;
                    case Label lbl:
                        StyleLabel(lbl, parent);
                        break;
                    case DataGridView dgv:
                        StyleDataGridView(dgv);
                        break;
                    case FlowLayoutPanel flp:
                        StyleFlowLayoutPanel(flp);
                        break;
                    case PictureBox pb:
                        StylePictureBox(pb);
                        break;
                }

                if (ctrl.HasChildren && !(ctrl is UserControl) && !(ctrl is NumericUpDown))
                {
                    ApplyToChildren(ctrl);
                }
            }
        }

        private static void StyleTextBox(TextBox tb, Control parent)
        {
            // Tek satırlık TextBox koruması: Multiline = true ASLA yapılmaz, mevcut yükseklik korunur.
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.BackColor = SurfaceWhite;
            tb.ForeColor = TextPrimary;
            tb.Font = InputFont;
            tb.BringToFront();

            HookInputBorderEvents(tb, parent);
        }

        private static void StyleComboBox(ComboBox cb, Control parent)
        {
            cb.FlatStyle = FlatStyle.Flat;
            cb.BackColor = SurfaceWhite;
            cb.ForeColor = TextPrimary;
            cb.Font = InputFont;
            cb.BringToFront();

            HookInputBorderEvents(cb, parent);
        }

        private static void StyleNumericUpDown(NumericUpDown nud, Control parent)
        {
            nud.BorderStyle = BorderStyle.FixedSingle;
            nud.BackColor = SurfaceWhite;
            nud.ForeColor = TextPrimary;
            nud.Font = NumericFont;
            nud.TextAlign = HorizontalAlignment.Center;
            nud.BringToFront();

            HookInputBorderEvents(nud, parent);
        }

        private static void HookInputBorderEvents(Control input, Control parent)
        {
            ThemeAttachment state = _attached.GetOrCreateValue(input);
            if (state.Initialized)
            {
                return;
            }
            state.Initialized = true;

            void InvalidateFrame(object? sender, EventArgs e)
            {
                if (!parent.IsDisposed)
                {
                    parent.Invalidate(Rectangle.Inflate(input.Bounds, 4, 4), false);
                }
            }

            input.Enter += InvalidateFrame;
            input.Leave += InvalidateFrame;
            input.VisibleChanged += InvalidateFrame;
            input.LocationChanged += InvalidateFrame;
            input.SizeChanged += InvalidateFrame;
        }

        private static void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Padding = new Padding(4, 0, 4, 0);
            btn.UseCompatibleTextRendering = false;
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;

            bool isCompact = btn.Name == "btnPlus" || btn.Name == "btnMinus";
            btn.Font = isCompact ? SmallButtonFont : ButtonFont;
            btn.FlatAppearance.BorderSize = isCompact ? 1 : 2;
            btn.FlatAppearance.BorderColor = BorderDark;

            Color bg;
            Color fg;
            Color hover;

            if (PrimaryButtonNames.Contains(btn.Name))
            {
                bg = PrimaryAccent;
                fg = SurfaceWhite;
                hover = PrimaryHover;
            }
            else if (DangerButtonNames.Contains(btn.Name))
            {
                bg = DangerBg;
                fg = SurfaceWhite;
                hover = DangerHover;
            }
            else
            {
                bg = SecondaryBtnBg;
                fg = TextPrimary;
                hover = SecondaryBtnHover;
            }

            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.FlatAppearance.MouseOverBackColor = hover;
            btn.FlatAppearance.MouseDownBackColor = hover;
            btn.BringToFront();
        }

        private static void StyleLabel(Label lbl, Control parent)
        {
            if (parent is ProductCard)
            {
                if (lbl.Name == "lblName")
                {
                    lbl.AutoSize = false;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                    lbl.ForeColor = TextPrimary;
                    lbl.BackColor = SurfaceWhite;
                    lbl.AutoEllipsis = true;
                }
                else if (lbl.Name == "lblPrice")
                {
                    lbl.AutoSize = false;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("Consolas", 12F, FontStyle.Bold);
                    lbl.ForeColor = PrimaryAccent;
                    lbl.BackColor = SurfaceWhite;
                }
                return;
            }

            if (parent is userCart)
            {
                if (lbl.Name == "lblName")
                {
                    lbl.AutoSize = false;
                    lbl.TextAlign = ContentAlignment.MiddleLeft;
                    lbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    lbl.ForeColor = TextPrimary;
                    lbl.BackColor = SurfaceWhite;
                    lbl.AutoEllipsis = true;
                }
                else if (lbl.Name == "lblQuantitiy")
                {
                    lbl.AutoSize = false;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = NumericFont;
                    lbl.ForeColor = TextPrimary;
                    lbl.BackColor = SurfaceStone;
                }
                else if (lbl.Name == "lblPrice")
                {
                    lbl.AutoSize = false;
                    lbl.TextAlign = ContentAlignment.MiddleRight;
                    lbl.Font = NumericFont;
                    lbl.ForeColor = PrimaryAccent;
                    lbl.BackColor = SurfaceWhite;
                }
                return;
            }

            if (parent is KitchenOrderTracker)
            {
                if (lbl.Name == "orderNumber")
                {
                    lbl.AutoSize = false;
                    lbl.TextAlign = ContentAlignment.MiddleLeft;
                    lbl.Font = HeaderFont;
                    lbl.ForeColor = TextPrimary;
                    lbl.BackColor = SurfaceWhite;
                }
                else if (lbl.Name == "orderDetails")
                {
                    lbl.AutoSize = false;
                    lbl.TextAlign = ContentAlignment.TopLeft;
                    lbl.Font = BodyFont;
                    lbl.ForeColor = TextSecondary;
                    lbl.BackColor = SurfaceWhite;
                    lbl.AutoEllipsis = true;
                }
                return;
            }

            // Form seviyesindeki etiketler
            if (lbl.Name == "lblUser")
            {
                lbl.AutoSize = false;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Font = SubHeaderFont;
                lbl.BackColor = SurfaceStone;
                lbl.ForeColor = TextPrimary;
            }
            else if (lbl.Name == "totalRevenueLabel")
            {
                lbl.AutoSize = false;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Font = NumericLargeFont;
                lbl.BackColor = SurfaceWhite;
                lbl.ForeColor = TextPrimary;
            }
            else if (lbl.Name == "lblTotPrice")
            {
                lbl.AutoSize = false;
                lbl.TextAlign = ContentAlignment.MiddleRight;
                lbl.Font = NumericLargeFont;
                lbl.ForeColor = PrimaryAccent;
                lbl.BackColor = CanvasBg;
            }
            else if (lbl.Name == "label1")
            {
                lbl.AutoSize = false;
                lbl.TextAlign = ContentAlignment.MiddleLeft;
                lbl.Font = BodyBoldFont;
                lbl.ForeColor = TextSecondary;
                lbl.BackColor = CanvasBg;
            }
            else
            {
                lbl.ForeColor = TextPrimary;
                lbl.Font = BodyFont;
            }
        }

        private static void StyleFlowLayoutPanel(FlowLayoutPanel flp)
        {
            flp.BackColor = flp.Name == "cart" ? SurfaceWhite : SurfaceStone;
            flp.ForeColor = TextPrimary;
            flp.BorderStyle = BorderStyle.FixedSingle;
            flp.Padding = flp.Name == "cart" ? new Padding(8) : new Padding(12);
            EnableDoubleBuffering(flp);
        }

        private static void StylePictureBox(PictureBox pb)
        {
            pb.BackColor = SurfaceStone;
            pb.BorderStyle = BorderStyle.FixedSingle;
        }

        private static void StyleDataGridView(DataGridView dgv)
        {
            EnableDoubleBuffering(dgv);
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = SurfaceWhite;
            dgv.GridColor = GridLine;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;
            dgv.RowTemplate.Height = 34;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = SecondaryBtnBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = SecondaryBtnBg;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextPrimary;
            dgv.ColumnHeadersDefaultCellStyle.Font = SubHeaderFont;

            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.BackColor = SurfaceWhite;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = RowSelectedBg;
            dgv.DefaultCellStyle.SelectionForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = BodyFont;

            dgv.AlternatingRowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = RowAltBg;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = RowSelectedBg;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextPrimary;

            ApplyGridRowHeights(dgv);

            ThemeAttachment state = _attached.GetOrCreateValue(dgv);
            if (!state.Initialized)
            {
                state.Initialized = true;
                dgv.DataBindingComplete += (_, __) => ApplyGridRowHeights(dgv);
                dgv.RowsAdded += (_, __) => ApplyGridRowHeights(dgv);
            }
        }

        private static void ApplyGridRowHeights(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                row.Height = 34;
            }
        }

        private static void AttachContainerPaint(Control root)
        {
            ThemeAttachment state = _attached.GetOrCreateValue(root);
            if (state.Initialized)
            {
                if (root is Form existingForm)
                {
                    ApplyResponsiveLayout(existingForm, state);
                }
                root.Invalidate();
                return;
            }
            state.Initialized = true;

            if (root is Form form)
            {
                CaptureBaseLayout(form, state);
                ApplyResponsiveLayout(form, state);

                form.Resize += (_, __) =>
                {
                    ApplyResponsiveLayout(form, state);
                    form.Invalidate();
                };
                form.SizeChanged += (_, __) =>
                {
                    ApplyResponsiveLayout(form, state);
                    form.Invalidate();
                };
                form.Paint += (s, e) => PaintFormSurface(form, e.Graphics, state.HeaderHeight);
            }
            else if (root is UserControl uc)
            {
                uc.Resize += (_, __) => uc.Invalidate();
                uc.Paint += (s, e) => PaintUserControlSurface(uc, e.Graphics);
            }

            root.Invalidate();
        }

        private static void CaptureBaseLayout(Form form, ThemeAttachment state)
        {
            var baseBounds = new Dictionary<Control, Rectangle>(form.Controls.Count);
            int minX = int.MaxValue;
            int minY = int.MaxValue;
            int maxX = int.MinValue;
            int maxY = int.MinValue;

            foreach (Control ctrl in form.Controls)
            {
                Rectangle r = ctrl.Bounds;
                baseBounds[ctrl] = r;
                if (r.Left < minX) minX = r.Left;
                if (r.Top < minY) minY = r.Top;
                if (r.Right > maxX) maxX = r.Right;
                if (r.Bottom > maxY) maxY = r.Bottom;
            }

            state.BaseBounds = baseBounds;
            state.BaseUnionBounds = baseBounds.Count > 0
                ? Rectangle.FromLTRB(minX, minY, maxX, maxY)
                : Rectangle.Empty;
            state.HeaderHeight = baseBounds.Count == 0
                ? 48
                : Math.Min(48, Math.Max(34, state.BaseUnionBounds.Top - 10));
        }

        private static void ApplyResponsiveLayout(Form form, ThemeAttachment state)
        {
            if (state.IsUpdatingLayout || state.BaseBounds == null || state.BaseBounds.Count == 0)
            {
                return;
            }

            if (form.WindowState == FormWindowState.Minimized ||
                form.ClientSize.Width <= 0 ||
                form.ClientSize.Height <= 0)
            {
                return;
            }

            state.IsUpdatingLayout = true;
            form.SuspendLayout();
            try
            {
                if (IsSingleCardForm(form))
                {
                    CenterControlsInViewport(form, state);
                }
                else if (form is homeScreen hs)
                {
                    LayoutHomeScreen(hs, state);
                }
                else if (form is adminPanel ap)
                {
                    LayoutAdminPanel(ap, state);
                }
                else if (form is KitchenForm || form is WaiterForm)
                {
                    LayoutSingleFlowForm(form, state);
                }
            }
            finally
            {
                form.ResumeLayout(true);
                state.IsUpdatingLayout = false;
            }
        }

        private static bool IsSingleCardForm(Form form)
        {
            return form is loginForm ||
                   form is register ||
                   form is resetPassword ||
                   form is addProduct ||
                   form is AuthenticationCode;
        }

        private static void CenterControlsInViewport(Form form, ThemeAttachment state)
        {
            Rectangle union = state.BaseUnionBounds;
            int headerH = state.HeaderHeight;
            int availW = form.ClientSize.Width;
            int availH = Math.Max(union.Height + 24, form.ClientSize.Height - headerH);

            int targetLeft = Math.Max(16, (availW - union.Width) / 2);
            int targetTop = Math.Max(headerH + 16, headerH + (availH - union.Height) / 2);

            int dx = targetLeft - union.Left;
            int dy = targetTop - union.Top;

            foreach (var kvp in state.BaseBounds!)
            {
                Control ctrl = kvp.Key;
                Rectangle b = kvp.Value;
                ctrl.Location = new Point(b.Left + dx, b.Top + dy);
            }
        }

        private static void LayoutHomeScreen(homeScreen form, ThemeAttachment state)
        {
            Control? products = form.Controls["products"];
            Control? cart = form.Controls["cart"];
            Control? adminBtn = form.Controls["adminPanel"];
            if (products == null || cart == null || adminBtn == null)
            {
                return;
            }

            Rectangle prodBase = state.BaseBounds![products];
            Rectangle cartBase = state.BaseBounds[cart];
            Rectangle adminBase = state.BaseBounds[adminBtn];

            int pad = prodBase.Left;
            int gap = Math.Max(16, cartBase.Left - prodBase.Right);
            int sidebarW = cartBase.Width;
            int w = form.ClientSize.Width;
            int h = form.ClientSize.Height;

            int sidebarLeft = Math.Max(pad + 320 + gap, w - pad - sidebarW);
            int prodW = Math.Max(320, sidebarLeft - gap - pad);
            int prodH = Math.Max(250, h - prodBase.Top - pad);

            products.Location = prodBase.Location;
            products.Size = new Size(prodW, prodH);

            int bottomBlockHeight = adminBase.Bottom - cartBase.Bottom;
            int newCartH = Math.Max(140, h - cartBase.Top - pad - bottomBlockHeight);

            cart.Location = new Point(sidebarLeft, cartBase.Top);
            cart.Size = new Size(sidebarW, newCartH);

            int dxSidebar = sidebarLeft - cartBase.Left;
            int dySidebar = newCartH - cartBase.Height;

            foreach (var kvp in state.BaseBounds)
            {
                Control ctrl = kvp.Key;
                if (ctrl == products || ctrl == cart)
                {
                    continue;
                }

                Rectangle b = kvp.Value;
                if (b.Left >= cartBase.Left - 4)
                {
                    ctrl.Location = new Point(b.Left + dxSidebar, b.Top + dySidebar);
                }
            }

            foreach (Control item in cart.Controls)
            {
                if (item is userCart)
                {
                    item.Width = Math.Max(260, cart.ClientSize.Width - 25);
                }
            }
        }

        private static void LayoutAdminPanel(adminPanel form, ThemeAttachment state)
        {
            Control? grid = form.Controls["salesDetails"];
            Control? revLabel = form.Controls["totalRevenueLabel"];
            Control? refreshBtn = form.Controls["refreshData"];
            Control? addUserBtn = form.Controls["addUser"];
            if (grid == null || revLabel == null || refreshBtn == null || addUserBtn == null)
            {
                return;
            }

            Rectangle gridBase = state.BaseBounds![grid];
            Rectangle revBase = state.BaseBounds[revLabel];
            Rectangle refreshBase = state.BaseBounds[refreshBtn];
            Rectangle addUserBase = state.BaseBounds[addUserBtn];

            int pad = gridBase.Left;
            int gap = Math.Max(16, revBase.Left - gridBase.Right);
            int sidebarW = revBase.Width;
            int w = form.ClientSize.Width;
            int h = form.ClientSize.Height;

            int sidebarLeft = Math.Max(pad + 420 + gap, w - pad - sidebarW);
            int gridW = Math.Max(420, sidebarLeft - gap - pad);
            int gridH = Math.Max(260, h - gridBase.Top - pad);

            grid.Location = gridBase.Location;
            grid.Size = new Size(gridW, gridH);

            int sidebarUnionH = addUserBase.Bottom - revBase.Top;
            int targetSidebarTop = gridBase.Top + Math.Max(0, (gridH - sidebarUnionH) / 2);
            int dxSidebar = sidebarLeft - revBase.Left;
            int dySidebar = targetSidebarTop - revBase.Top;

            revLabel.Location = new Point(revBase.Left + dxSidebar, revBase.Top + dySidebar);
            refreshBtn.Location = new Point(refreshBase.Left + dxSidebar, refreshBase.Top + dySidebar);
            addUserBtn.Location = new Point(addUserBase.Left + dxSidebar, addUserBase.Top + dySidebar);
        }

        private static void LayoutSingleFlowForm(Form form, ThemeAttachment state)
        {
            foreach (var kvp in state.BaseBounds!)
            {
                if (kvp.Key is FlowLayoutPanel flp)
                {
                    Rectangle b = kvp.Value;
                    int pad = b.Left;
                    flp.Location = b.Location;
                    flp.Size = new Size(
                        Math.Max(300, form.ClientSize.Width - 2 * pad),
                        Math.Max(240, form.ClientSize.Height - b.Top - pad));
                }
            }
        }

        private static void PaintFormSurface(Form form, Graphics g, int headerHeight)
        {
            g.SmoothingMode = SmoothingMode.None;

            if (headerHeight <= 0)
            {
                headerHeight = 48;
            }

            // 1. Üst Endüstriyel Başlık Şeridi
            using (var headerBrush = new SolidBrush(SurfaceStone))
            {
                g.FillRectangle(headerBrush, 0, 0, form.ClientSize.Width, headerHeight);
            }
            using (var accentBrush = new SolidBrush(PrimaryAccent))
            {
                g.FillRectangle(accentBrush, 0, 0, 10, headerHeight);
            }
            using (var borderPen = new Pen(BorderDark, 2))
            {
                g.DrawLine(borderPen, 0, headerHeight, form.ClientSize.Width, headerHeight);
            }

            string title = GetFormHeaderTitle(form);
            TextRenderer.DrawText(
                g,
                title,
                HeaderFont,
                new Rectangle(22, 0, Math.Max(100, form.ClientSize.Width - 44), headerHeight),
                TextPrimary,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

            // 2. Tek Kartlı Formlarda Arka Plan Kart Çerçevesi (DPI uyumlu dinamik sınır)
            Rectangle? cardRect = GetCenteredCardBounds(form, headerHeight);
            if (cardRect.HasValue)
            {
                Rectangle r = cardRect.Value;
                using (var shadowBrush = new SolidBrush(BorderDark))
                {
                    g.FillRectangle(shadowBrush, r.X + 4, r.Y + 4, r.Width, r.Height);
                }
                using (var cardBrush = new SolidBrush(SurfaceWhite))
                {
                    g.FillRectangle(cardBrush, r);
                }
                using (var cardPen = new Pen(BorderDark, 2))
                {
                    g.DrawRectangle(cardPen, r);
                }
            }

            // 3. Görünür Giriş ve Ana Blok Kontrolleri Etrafına Keskin 2px Brütalist Çerçeve
            DrawControlFrames(form, g);
        }

        private static void PaintUserControlSurface(UserControl uc, Graphics g)
        {
            g.SmoothingMode = SmoothingMode.None;

            if (uc is ProductCard)
            {
                int dividerY = (int)(uc.ClientSize.Height * 0.52f);
                using (var dividerPen = new Pen(GridLine, 1))
                {
                    g.DrawLine(dividerPen, 12, dividerY, uc.ClientSize.Width - 12, dividerY);
                }
                using (var borderPen = new Pen(BorderDark, 2))
                {
                    g.DrawRectangle(borderPen, 1, 1, uc.ClientSize.Width - 2, uc.ClientSize.Height - 2);
                }
            }
            else if (uc is userCart)
            {
                using (var borderPen = new Pen(BorderDark, 1))
                {
                    g.DrawRectangle(borderPen, 0, 0, uc.ClientSize.Width - 1, uc.ClientSize.Height - 1);
                }
            }
            else if (uc is KitchenOrderTracker)
            {
                using (var accentBrush = new SolidBrush(PrimaryAccent))
                {
                    g.FillRectangle(accentBrush, 0, 0, 6, uc.ClientSize.Height);
                }
                using (var borderPen = new Pen(BorderDark, 2))
                {
                    g.DrawRectangle(borderPen, 1, 1, uc.ClientSize.Width - 2, uc.ClientSize.Height - 2);
                }
            }
        }

        private static void DrawControlFrames(Control parent, Graphics g)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (!ctrl.Visible)
                {
                    continue;
                }

                if (ctrl is TextBox || ctrl is ComboBox || ctrl is NumericUpDown)
                {
                    Color frameColor = ctrl.Focused ? PrimaryAccent : BorderDark;
                    using (var pen = new Pen(frameColor, 2))
                    {
                        Rectangle frame = new Rectangle(ctrl.Left - 1, ctrl.Top - 1, ctrl.Width + 1, ctrl.Height + 1);
                        g.DrawRectangle(pen, frame);
                    }
                }
                else if (ctrl is FlowLayoutPanel || ctrl is DataGridView ||
                         ctrl.Name == "totalRevenueLabel" || ctrl.Name == "lblUser")
                {
                    using (var pen = new Pen(BorderDark, 2))
                    {
                        Rectangle frame = new Rectangle(ctrl.Left - 1, ctrl.Top - 1, ctrl.Width + 1, ctrl.Height + 1);
                        g.DrawRectangle(pen, frame);
                    }
                }
            }
        }

        private static Rectangle? GetCenteredCardBounds(Form form, int headerHeight)
        {
            bool isSingleCardForm =
                form is loginForm ||
                form is register ||
                form is resetPassword ||
                form is addProduct ||
                form is AuthenticationCode;

            if (!isSingleCardForm || form.Controls.Count == 0)
            {
                return null;
            }

            int minX = int.MaxValue;
            int minY = int.MaxValue;
            int maxX = int.MinValue;
            int maxY = int.MinValue;

            foreach (Control ctrl in form.Controls)
            {
                if (ctrl.Left < minX) minX = ctrl.Left;
                if (ctrl.Top < minY) minY = ctrl.Top;
                if (ctrl.Right > maxX) maxX = ctrl.Right;
                if (ctrl.Bottom > maxY) maxY = ctrl.Bottom;
            }

            int padX = form is AuthenticationCode ? 16 : 26;
            int padTop = form is AuthenticationCode ? 16 : 22;
            int padBottom = form is AuthenticationCode ? 18 : 24;

            int cardX = Math.Max(8, minX - padX);
            int cardY = Math.Max(headerHeight + 6, minY - padTop);
            int cardRight = Math.Min(form.ClientSize.Width - 12, maxX + padX);
            int cardBottom = Math.Min(form.ClientSize.Height - 12, maxY + padBottom);

            return new Rectangle(cardX, cardY, Math.Max(40, cardRight - cardX), Math.Max(40, cardBottom - cardY));
        }

        private static string GetFormHeaderTitle(Form form)
        {
            return form switch
            {
                loginForm => "RESTORAN YONETIM // KULLANICI GIRISI",
                register => "RESTORAN YONETIM // YENI KULLANICI KAYDI",
                resetPassword => "RESTORAN YONETIM // SIFRE SIFIRLAMA",
                AuthenticationCode => "DOGRULAMA // E-POSTA KODU",
                addProduct => "URUN YONETIMI // YENI URUN EKLE",
                homeScreen => "POS TERMINAL // SIPARIS VE SEPET YONETIMI",
                adminPanel => "YONETIM PANELI // SATIS ANALIZI VE KULLANICI",
                KitchenForm => "MUTFAK EKRANI // SIPARIS DETAYLARI",
                WaiterForm => "GARSON TAKIP // AKTIF SIPARISLER",
                _ => "RESTORAN YONETIM SISTEMI"
            };
        }

        private static void EnableDoubleBuffering(Control control)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            try
            {
                typeof(Control)
                    .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                    ?.SetValue(control, true, null);
            }
            catch
            {
                // Güvenli yoksayma
            }
        }

        /// <summary>
        /// Form üzerindeki tüm kontrollerin görünürlük, sıfırdan büyük boyut ve çakışma denetimini yapar.
        /// </summary>
        public static List<string> ValidateLayout(Control root)
        {
            var issues = new List<string>();
            var visibleSiblings = new List<Control>();

            foreach (Control ctrl in root.Controls)
            {
                if (ctrl.Width <= 0 || ctrl.Height <= 0)
                {
                    issues.Add($"{root.Name}.{ctrl.Name}: gecersiz boyut {ctrl.Size}");
                }

                if (ctrl is Button btn)
                {
                    if (btn.TextAlign != ContentAlignment.MiddleCenter)
                    {
                        issues.Add($"{root.Name}.{btn.Name}: TextAlign MiddleCenter degil ({btn.TextAlign})");
                    }
                    Size textSize = TextRenderer.MeasureText(btn.Text, btn.Font);
                    if (textSize.Width > btn.Width - 4)
                    {
                        issues.Add($"{root.Name}.{btn.Name}: metin '{btn.Text}' ({textSize.Width}px) buton genisligini ({btn.Width}px) asiyor");
                    }
                }

                if (ctrl.Visible)
                {
                    visibleSiblings.Add(ctrl);
                }

                if (ctrl.HasChildren && !(ctrl is NumericUpDown))
                {
                    issues.AddRange(ValidateLayout(ctrl));
                }
            }

            for (int i = 0; i < visibleSiblings.Count; i++)
            {
                for (int j = i + 1; j < visibleSiblings.Count; j++)
                {
                    Control a = visibleSiblings[i];
                    Control b = visibleSiblings[j];
                    if (a.Bounds.IntersectsWith(b.Bounds))
                    {
                        issues.Add($"{root.Name}: '{a.Name}' ({a.Bounds}) ile '{b.Name}' ({b.Bounds}) cakismakta");
                    }
                }
            }

            return issues;
        }
    }
}
