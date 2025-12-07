using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace VirtualKeysMod
{
    /// <summary>The mod entry point.</summary>
    public class ModEntry : Mod
    {
        /********* 配置部分 *********/
        private ModConfig config;
        
        /********* 纹理和状态 *********/
        private Texture2D buttonTexture;
        private Texture2D buttonPressedTexture;
        private Rectangle pageUpButtonRect;
        private Rectangle pageDownButtonRect;
        
        /********* 按键状态 *********/
        private bool pageUpPressed = false;
        private bool pageDownPressed = false;
        private bool pageUpTouchPressed = false;
        private bool pageDownTouchPressed = false;
        
        /********* 常量 *********/
        private const int BUTTON_SIZE = 60;
        private const int BUTTON_SPACING = 10;
        
        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
        {
            // 读取配置
            config = helper.ReadConfig<ModConfig>();
            
            // 创建纹理
            CreateTextures();
            
            // 初始化按钮位置
            InitializeButtonPositions();
            
            // 订阅事件
            helper.Events.GameLoop.GameLaunched += OnGameLaunched;
            helper.Events.Display.Rendered += OnRendered;
            helper.Events.Input.ButtonPressed += OnButtonPressed;
            helper.Events.Input.ButtonReleased += OnButtonReleased;
            helper.Events.GameLoop.UpdateTicking += OnUpdateTicking;
            
            this.Monitor.Log("虚拟按键模组已加载！", LogLevel.Info);
        }
        
        /// <summary>创建按钮纹理</summary>
        private void CreateTextures()
        {
            // 创建PageUp按钮纹理（正常状态）
            buttonTexture = new Texture2D(Game1.graphics.GraphicsDevice, 1, 1);
            buttonTexture.SetData(new[] { new Color(0, 0, 0, 180) });
            
            // 创建按钮纹理（按下状态）
            buttonPressedTexture = new Texture2D(Game1.graphics.GraphicsDevice, 1, 1);
            buttonPressedTexture.SetData(new[] { new Color(255, 255, 0, 180) });
        }
        
        /// <summary>初始化按钮位置</summary>
        private void InitializeButtonPositions()
        {
            // 使用配置中的坐标，如果没有配置则使用默认值
            int pageUpX = config?.PageUpButtonX ?? 20;
            int pageUpY = config?.PageUpButtonY ?? 200;
            int pageDownX = config?.PageDownButtonX ?? 20;
            int pageDownY = config?.PageDownButtonY ?? 280;
            
            pageUpButtonRect = new Rectangle(pageUpX, pageUpY, BUTTON_SIZE, BUTTON_SIZE);
            pageDownButtonRect = new Rectangle(pageDownX, pageDownY, BUTTON_SIZE, BUTTON_SIZE);
        }
        
        /// <summary>游戏启动时触发</summary>
        private void OnGameLaunched(object sender, GameLaunchedEventArgs e)
        {
            // 尝试注册GMCM配置菜单
            try
            {
                var api = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
                if (api != null)
                {
                    RegisterConfigMenu(api);
                }
            }
            catch (Exception ex)
            {
                this.Monitor.Log($"无法加载GMCM菜单: {ex.Message}", LogLevel.Warn);
            }
        }
        
        /// <summary>注册配置菜单</summary>
        private void RegisterConfigMenu(IGenericModConfigMenuApi api)
        {
            api.Register(
                mod: this.ModManifest,
                reset: () => config = new ModConfig(),
                save: () => this.Helper.WriteConfig(config)
            );
            
            api.AddSectionTitle(
                mod: this.ModManifest,
                text: () => "虚拟按键位置配置"
            );
            
            api.AddNumberOption(
                mod: this.ModManifest,
                name: () => "PageUp按钮X坐标",
                tooltip: () => "PageUp虚拟按钮的X坐标位置",
                getValue: () => config.PageUpButtonX,
                setValue: (value) => config.PageUpButtonX = value,
                min: 0,
                max: 2000
            );
            
            api.AddNumberOption(
                mod: this.ModManifest,
                name: () => "PageUp按钮Y坐标",
                tooltip: () => "PageUp虚拟按钮的Y坐标位置",
                getValue: () => config.PageUpButtonY,
                setValue: (value) => config.PageUpButtonY = value,
                min: 0,
                max: 2000
            );
            
            api.AddNumberOption(
                mod: this.ModManifest,
                name: () => "PageDown按钮X坐标",
                tooltip: () => "PageDown虚拟按钮的X坐标位置",
                getValue: () => config.PageDownButtonX,
                setValue: (value) => config.PageDownButtonX = value,
                min: 0,
                max: 2000
            );
            
            api.AddNumberOption(
                mod: this.ModManifest,
                name: () => "PageDown按钮Y坐标",
                tooltip: () => "PageDown虚拟按钮的Y坐标位置",
                getValue: () => config.PageDownButtonY,
                setValue: (value) => config.PageDownButtonY = value,
                min: 0,
                max: 2000
            );
            
            api.AddSectionTitle(
                mod: this.ModManifest,
                text: () => "其他设置"
            );
            
            api.AddBoolOption(
                mod: this.ModManifest,
                name: () => "显示按钮标签",
                tooltip: () => "是否在按钮上显示文字标签",
                getValue: () => config.ShowLabels,
                setValue: (value) => config.ShowLabels = value
            );
            
            api.AddBoolOption(
                mod: this.ModManifest,
                name: () => "仅在菜单中显示",
                tooltip: () => "仅在游戏菜单打开时显示虚拟按钮",
                getValue: () => config.ShowOnlyInMenu,
                setValue: (value) => config.ShowOnlyInMenu = value
            );
        }
        
        /// <summary>更新游戏逻辑时触发</summary>
        private void OnUpdateTicking(object sender, UpdateTickingEventArgs e)
        {
            // 只在不是世界未就绪时处理触摸输入
            if (!Context.IsWorldReady) return;
            
            // 检查触摸输入
            ProcessTouchInput();
            
            // 更新按钮位置（如果配置改变了）
            if (config != null && 
                (pageUpButtonRect.X != config.PageUpButtonX || 
                 pageUpButtonRect.Y != config.PageUpButtonY))
            {
                pageUpButtonRect.X = config.PageUpButtonX;
                pageUpButtonRect.Y = config.PageUpButtonY;
            }
            
            if (config != null && 
                (pageDownButtonRect.X != config.PageDownButtonX || 
                 pageDownButtonRect.Y != config.PageDownButtonY))
            {
                pageDownButtonRect.X = config.PageDownButtonX;
                pageDownButtonRect.Y = config.PageDownButtonY;
            }
        }
        
        /// <summary>处理触摸输入</summary>
        private void ProcessTouchInput()
        {
            try
            {
                // 获取触摸状态
                var touchState = TouchPanel.GetState();
                
                // 重置触摸按下状态
                bool wasPageUpPressed = pageUpTouchPressed;
                bool wasPageDownPressed = pageDownTouchPressed;
                pageUpTouchPressed = false;
                pageDownTouchPressed = false;
                
                // 检查每个触摸点
                foreach (var touch in touchState)
                {
                    var touchPos = new Point((int)touch.Position.X, (int)touch.Position.Y);
                    
                    // 检查PageUp按钮
                    if (pageUpButtonRect.Contains(touchPos))
                    {
                        pageUpTouchPressed = true;
                        if (!wasPageUpPressed)
                        {
                            // 模拟PageUp按下
                            SimulateKeyPress(Keys.PageUp, true);
                        }
                    }
                    
                    // 检查PageDown按钮
                    if (pageDownButtonRect.Contains(touchPos))
                    {
                        pageDownTouchPressed = true;
                        if (!wasPageDownPressed)
                        {
                            // 模拟PageDown按下
                            SimulateKeyPress(Keys.PageDown, true);
                        }
                    }
                }
                
                // 如果之前按下但现在没有按下，发送释放事件
                if (wasPageUpPressed && !pageUpTouchPressed)
                {
                    SimulateKeyPress(Keys.PageUp, false);
                }
                
                if (wasPageDownPressed && !pageDownTouchPressed)
                {
                    SimulateKeyPress(Keys.PageDown, false);
                }
            }
            catch (Exception ex)
            {
                // 忽略触摸处理中的错误
                this.Monitor.Log($"触摸处理错误: {ex.Message}", LogLevel.Trace);
            }
        }
        
        /// <summary>模拟按键事件</summary>
        private void SimulateKeyPress(Keys key, bool pressed)
        {
            try
            {
                // 使用SMAPI的输入状态模拟按键
                var input = this.Helper.Input.GetState();
                var state = new InputState();
                
                if (pressed)
                {
                    // 发送按下事件
                    var buttonPressedArgs = new ButtonPressedEventArgs(
                        new SButton(key.ToString()),
                        new SButtonState(true, false, false)
                    );
                    this.Helper.Events.Input.RaiseButtonPressed(buttonPressedArgs);
                    
                    // 更新游戏输入状态
                    if (key == Keys.PageUp) pageUpPressed = true;
                    if (key == Keys.PageDown) pageDownPressed = true;
                }
                else
                {
                    // 发送释放事件
                    var buttonReleasedArgs = new ButtonReleasedEventArgs(
                        new SButton(key.ToString()),
                        new SButtonState(false, false, false)
                    );
                    this.Helper.Events.Input.RaiseButtonReleased(buttonReleasedArgs);
                    
                    // 更新游戏输入状态
                    if (key == Keys.PageUp) pageUpPressed = false;
                    if (key == Keys.PageDown) pageDownPressed = false;
                }
            }
            catch (Exception ex)
            {
                this.Monitor.Log($"模拟按键错误: {ex.Message}", LogLevel.Trace);
            }
        }
        
        /// <summary>物理按键按下时触发</summary>
        private void OnButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            // 记录物理按键状态
            if (e.Button == SButton.PageUp)
            {
                pageUpPressed = true;
            }
            else if (e.Button == SButton.PageDown)
            {
                pageDownPressed = true;
            }
        }
        
        /// <summary>物理按键释放时触发</summary>
        private void OnButtonReleased(object sender, ButtonReleasedEventArgs e)
        {
            // 记录物理按键状态
            if (e.Button == SButton.PageUp)
            {
                pageUpPressed = false;
            }
            else if (e.Button == SButton.PageDown)
            {
                pageDownPressed = false;
            }
        }
        
        /// <summary>渲染时触发（在所有UI层之后）</summary>
        private void OnRendered(object sender, RenderedEventArgs e)
        {
            // 检查是否应该显示按钮
            if (config != null && config.ShowOnlyInMenu && !Game1.activeClickableMenu?.Equals(Game1.activeClickableMenu) == true)
            {
                return;
            }
            
            // 开始绘制
            e.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);
            
            try
            {
                // 绘制PageUp按钮
                Texture2D pageUpTex = (pageUpPressed || pageUpTouchPressed) ? buttonPressedTexture : buttonTexture;
                e.SpriteBatch.Draw(pageUpTex, pageUpButtonRect, Color.White);
                
                // 绘制PageDown按钮
                Texture2D pageDownTex = (pageDownPressed || pageDownTouchPressed) ? buttonPressedTexture : buttonTexture;
                e.SpriteBatch.Draw(pageDownTex, pageDownButtonRect, Color.White);
                
                // 如果启用标签，绘制按钮文字
                if (config?.ShowLabels ?? true)
                {
                    // 绘制PageUp标签
                    DrawCenteredString(e.SpriteBatch, "PgUp", 
                        new Vector2(pageUpButtonRect.Center.X, pageUpButtonRect.Center.Y), 
                        Color.White, 0.8f);
                    
                    // 绘制PageDown标签
                    DrawCenteredString(e.SpriteBatch, "PgDn", 
                        new Vector2(pageDownButtonRect.Center.X, pageDownButtonRect.Center.Y), 
                        Color.White, 0.8f);
                }
            }
            catch (Exception ex)
            {
                this.Monitor.Log($"渲染错误: {ex.Message}", LogLevel.Trace);
            }
            
            e.SpriteBatch.End();
        }
        
        /// <summary>绘制居中的字符串</summary>
        private void DrawCenteredString(SpriteBatch spriteBatch, string text, Vector2 position, Color color, float scale = 1.0f)
        {
            Vector2 stringSize = Game1.smallFont.MeasureString(text) * scale;
            Vector2 drawPosition = position - stringSize / 2f;
            
            spriteBatch.DrawString(
                Game1.smallFont,
                text,
                drawPosition,
                color,
                0f,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0f
            );
        }
        
        /// <summary>模组退出时清理资源</summary>
        public override object GetApi()
        {
            return null;
        }
    }
    
    /// <summary>模组配置类</summary>
    public class ModConfig
    {
        /// <summary>PageUp按钮的X坐标</summary>
        public int PageUpButtonX { get; set; } = 20;
        
        /// <summary>PageUp按钮的Y坐标</summary>
        public int PageUpButtonY { get; set; } = 200;
        
        /// <summary>PageDown按钮的X坐标</summary>
        public int PageDownButtonX { get; set; } = 20;
        
        /// <summary>PageDown按钮的Y坐标</summary>
        public int PageDownButtonY { get; set; } = 280;
        
        /// <summary>是否显示按钮标签</summary>
        public bool ShowLabels { get; set; } = true;
        
        /// <summary>是否仅在菜单中显示</summary>
        public bool ShowOnlyInMenu { get; set; } = false;
    }
    
    /// <summary>Generic Mod Config Menu API接口</summary>
    public interface IGenericModConfigMenuApi
    {
        void Register(IManifest mod, Action reset, Action save, bool titleScreenOnly = false);
        void AddSectionTitle(IManifest mod, Func<string> text, Func<string> tooltip = null);
        void AddNumberOption(IManifest mod, Func<int> getValue, Action<int> setValue, Func<string> name, Func<string> tooltip = null, int? min = null, int? max = null, int? interval = null, Func<int, string> formatValue = null, string fieldId = null);
        void AddBoolOption(IManifest mod, Func<bool> getValue, Action<bool> setValue, Func<string> name, Func<string> tooltip = null, string fieldId = null);
    }
}
