using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace StreetFighterClone
{
    public enum GameMode { Menu, Playing, GameOver }

    public partial class Form1 : Form
    {
        GameMode currentMode = GameMode.Menu;
        
        string playerChar = "RYU";
        string aiChar = "CHUNLI";
        
        int playerHealth = 100;
        int aiHealth = 100;

        Image player;
        Image background;
        Image aiImage;
        Image fireball;
        
        int playerX = 50;
        int playerY = 300;
        int aiX = 500;
        int aiY = 300; // Using 300 to match player height generally
        int fireballX;
        int fireballY;
        
        int aiMoveTime = 0;
        int actionStrength = 0;
        int endFrame = 0;
        int backgroundPosition = 0;
        int totalFrame = 0;
        int bg_number = 2;
        float num;
        
        bool goLeft, goRight;
        bool directionPressed;
        bool playingAction;
        bool shotFireBall;
        
        int aiTotalFrame = 0;
        int aiEndFrame = 0;
        float aiNum = 0;
        bool aiPlayingAction = false;
        bool aiGoLeft = false;
        bool aiGoRight = false;
        int aiActionCooldown = 50;
        int aiActionStrength = 0;
        Random rnd = new Random();
        
        List<string> background_images = new List<string>();
        System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();

        public Form1()
        {
            InitializeComponent();
            
            this.DoubleBuffered = true;
            this.ClientSize = new Size(800, 600);

            this.KeyDown += new KeyEventHandler(this.KeyIsDown);
            this.KeyUp += new KeyEventHandler(this.KeyIsUp);
            this.Paint += new PaintEventHandler(this.FormPaintEvent);
            
            gameTimer.Interval = 20;
            gameTimer.Tick += new EventHandler(this.GameTimerEvent);
            gameTimer.Start();
        }

        private string GetAssetRaw(string charName, string actionName) {
            if (charName == "RYU") {
                if (actionName == "standing") return "standing.gif";
                if (actionName == "backwards") return "backwards.gif";
                if (actionName == "forwards") return "forwards.gif";
                if (actionName == "punch1") return "punch1.gif";
                if (actionName == "punch2") return "punch2.gif";
                if (actionName == "fireball") return "fireball.gif";
                if (actionName == "fireball_final") return "FireBallFinal.gif";
                if (actionName == "hit") return "standing.gif"; // Placeholder for RYU hit
            } else {
                // Chunli assets
                if (actionName == "standing") return @"chunli\chunny-fighting-stance.gif";
                if (actionName == "backwards") return @"chunli\chun-walkbackwards.gif";
                if (actionName == "forwards") return @"chunli\chunny-walking.gif";
                if (actionName == "punch1") return @"chunli\chun-attack1.gif";
                if (actionName == "punch2") return @"chunli\chuny-attack2.gif";
                if (actionName == "fireball") return @"chunli\chunli-throwingfireball.gif";
                if (actionName == "fireball_final") return @"chunli\FireBallFinal.gif";
                if (actionName == "hit") return @"chunli\chunny-fighting-stance.gif";
            }
            return "standing.gif";
        }

        private string GetAsset(string charName, string actionName) {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, GetAssetRaw(charName, actionName));
        }

        private void StartGame() {
            playerHealth = 100;
            aiHealth = 100;
            playerX = 50;
            playerY = 400; // adjusted for proper grounding
            aiX = 550;
            aiY = 400;     // adjusted for proper grounding
            backgroundPosition = 0;
            shotFireBall = false;
            
            currentMode = GameMode.Playing;
            
            string bgDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "background");
            if (Directory.Exists(bgDir))
            {
                background_images = Directory.GetFiles(bgDir, "*.jpg").ToList();
            }
            if (background_images.Count > 0)
            {
                int targetIndex = background_images.FindIndex(f => f.EndsWith("background3.jpg", StringComparison.OrdinalIgnoreCase));
                if (targetIndex >= 0) {
                    bg_number = targetIndex;
                } else if (bg_number >= background_images.Count) {
                    bg_number = 0;
                }
                background = Image.FromFile(background_images[bg_number]);
            }
            
            ResetPlayer();
            ResetAI();
            
            this.Invalidate();
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (currentMode != GameMode.Playing) return;

            if (e.KeyCode == Keys.Left && !directionPressed)
            {
                MovePlayerAnimation("left");
            }
            if (e.KeyCode == Keys.Right && !directionPressed)
            {
                MovePlayerAnimation("right");
            }
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (currentMode == GameMode.Menu) {
                if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1) {
                    playerChar = "RYU";
                    aiChar = "CHUNLI";
                    StartGame();
                } else if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2) {
                    playerChar = "CHUNLI";
                    aiChar = "RYU";
                    StartGame();
                }
                return;
            }
            else if (currentMode == GameMode.GameOver) {
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) {
                    currentMode = GameMode.Menu;
                }
                return;
            }

            if (e.KeyCode == Keys.X)
            {
                if (bg_number < background_images.Count - 1)
                {
                    bg_number++;
                }
                else
                {
                    bg_number = 0;
                }
                if (background_images.Count > 0) {
                    background = Image.FromFile(background_images[bg_number]);
                }
                backgroundPosition = 0;
                aiMoveTime = 0;
                aiX = 550;
            }
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Left)
            {
                goLeft = false;
                goRight = false;
                directionPressed = false;
                ResetPlayer();
            }
            if (e.KeyCode == Keys.A && !playingAction && !goLeft && !goRight)
            {
                SetPlayerAction(GetAsset(playerChar, "punch2"), 2);
            }
            if (e.KeyCode == Keys.S && !playingAction && !goLeft && !goRight)
            {
                SetPlayerAction(GetAsset(playerChar, "punch1"), 5);
            }
            if (e.KeyCode == Keys.D && !playingAction && !goLeft && !goRight && !shotFireBall)
            {
                SetPlayerAction(GetAsset(playerChar, "fireball"), 15);
            }
        }

        private void FormPaintEvent(object sender, PaintEventArgs e)
        {
            if (currentMode == GameMode.Menu) {
                e.Graphics.Clear(Color.Black);
                e.Graphics.DrawString("STREET FIGHTER CLONE", new Font("Arial", 40, FontStyle.Bold), Brushes.White, 70, 100);
                e.Graphics.DrawString("Press 1 to play as RYU", new Font("Arial", 25), Brushes.Yellow, 200, 250);
                e.Graphics.DrawString("Press 2 to play as CHUNLI", new Font("Arial", 25), Brushes.Red, 150, 320);
                return;
            }

            if (currentMode == GameMode.GameOver) {
                e.Graphics.Clear(Color.DarkRed);
                e.Graphics.DrawString("K.O. - GAME OVER", new Font("Arial", 50, FontStyle.Bold), Brushes.Yellow, 100, 200);
                e.Graphics.DrawString((playerHealth <= 0 ? aiChar : playerChar) + " WINS!", new Font("Arial", 30, FontStyle.Bold), Brushes.White, 250, 300);
                e.Graphics.DrawString("Press ENTER to return to Menu", new Font("Arial", 20), Brushes.White, 180, 400);
                return;
            }

            // Draw Background
            if (background != null) 
            {
                e.Graphics.DrawImage(background, new Rectangle(backgroundPosition, 0, background.Width, this.ClientSize.Height));
            }
            
            // Draw Player
            if (player != null) 
                e.Graphics.DrawImage(player, new Point(playerX, playerY - player.Height + 100)); // offset anchor
            
            // Draw AI (horizontally flipped towards player)
            if (aiImage != null) {
                int drawAiY = aiY - aiImage.Height + 100; // offset anchor
                e.Graphics.DrawImage(aiImage, aiX + aiImage.Width, drawAiY, -aiImage.Width, aiImage.Height);
            }
            
            // Draw Fireball
            if (shotFireBall && fireball != null)
            {
                e.Graphics.DrawImage(fireball, new Point(fireballX, fireballY));
            }

            // Draw UI HUD (Health Bars & Names)
            // Player HUD
            e.Graphics.DrawString(playerChar, new Font("Arial", 16, FontStyle.Bold | FontStyle.Italic), Brushes.Yellow, 50, 20);
            e.Graphics.FillRectangle(Brushes.White, 48, 48, 304, 24); // Border
            e.Graphics.FillRectangle(Brushes.DarkRed, 50, 50, 300, 20); // Background Empty
            e.Graphics.FillRectangle(Brushes.Yellow, 50, 50, Math.Max(0, playerHealth * 3), 20); // HP
            
            // AI HUD
            e.Graphics.DrawString(aiChar, new Font("Arial", 16, FontStyle.Bold | FontStyle.Italic), Brushes.Yellow, 450, 20);
            e.Graphics.FillRectangle(Brushes.White, 448, 48, 304, 24); // Border
            e.Graphics.FillRectangle(Brushes.DarkRed, 450, 50, 300, 20); // Background Empty
            int aiHpWidth = Math.Max(0, aiHealth * 3);
            e.Graphics.FillRectangle(Brushes.Yellow, 450 + (300 - aiHpWidth), 50, aiHpWidth, 20); // HP right-aligned
        }

        private void GameTimerEvent(object sender, EventArgs e)
        {
            this.Invalidate();
            if (currentMode != GameMode.Playing) return;

            ImageAnimator.UpdateFrames();
            MovePlayerandBackground();
            CheckPunchHit();
            
            if (playingAction)
            {
                if (num < totalFrame)
                {
                    num += 0.5f;
                }
            }
            if (num >= totalFrame && playingAction)
            {
                ResetPlayer();
            }

            // fireball logic
            if (shotFireBall)
            {
                fireballX += 13;
                CheckFireballHit();
            }
            if (fireballX > this.ClientSize.Width)
            {
                shotFireBall = false;
            }
            if (!shotFireBall && num > endFrame && aiMoveTime == 0 && actionStrength >= 15 && playingAction)
            {
                ShootFireball();
            }

            // AI hit logic (stun)
            if (aiMoveTime > 0)
            {
                aiMoveTime--;
                if (aiMoveTime > 0) {
                    aiX += 3; // knockback
                }
                
                if (aiMoveTime == 0) {
                    if (aiHealth <= 0) {
                        currentMode = GameMode.GameOver;
                    } else {
                        ResetAI(); // go back to stance
                    }
                }
            }

            // AI Logic Processing
            if (aiMoveTime == 0 && currentMode == GameMode.Playing)
            {
                if (aiPlayingAction)
                {
                    if (aiNum < aiTotalFrame) aiNum += 0.5f;
                    
                    if (aiNum > aiEndFrame / 2.0f && !aiGoLeft && !aiGoRight)
                    {
                        CheckAIPunchHit();
                    }
                    
                    if (aiNum >= aiTotalFrame)
                    {
                        ResetAI();
                    }
                }
                else
                {
                    // AI Decision Making
                    aiActionCooldown--;
                    if (aiActionCooldown <= 0)
                    {
                        aiActionCooldown = rnd.Next(20, 60);
                        int decision = rnd.Next(0, 100);
                        int distance = Math.Abs(aiX - playerX);
                        
                        if (distance < 150) {
                            // Close combat
                            if (decision < 60) {
                                SetAIAction(GetAsset(aiChar, rnd.Next(0,2) == 0 ? "punch1" : "punch2"), 5);
                            } else if (decision < 80) {
                                MoveAI("right"); // move away
                                aiActionCooldown = 20;
                            } else {
                                MoveAI("left"); // move towards
                                aiActionCooldown = 20;
                            }
                        } else {
                            // Far away
                            if (decision < 20) {
                                SetAIAction(GetAsset(aiChar, "punch2"), 5); // simplified far attack
                            } else if (decision < 90) {
                                MoveAI("left");
                                aiActionCooldown = 30;
                            } else {
                                MoveAI("right");
                                aiActionCooldown = 20;
                            }
                        }
                    }
                    
                    // apply AI movement
                    if (aiGoLeft) { aiX -= 4; if (aiX < playerX + 70) aiX = playerX + 70; }
                    if (aiGoRight) { aiX += 4; }
                }
            }

            if (aiX > this.ClientSize.Width - (aiImage?.Width ?? 50))
            {
                aiX = this.ClientSize.Width - (aiImage?.Width ?? 50);
            }
        }

        private void SetUpAnimation(Image img, out int tFrame, out int eFrame)
        {
            tFrame = 0;
            eFrame = 0;
            if (img == null) return;
            ImageAnimator.Animate(img, this.OnFrameChangedHandler);
            FrameDimension dimentions = new FrameDimension(img.FrameDimensionsList[0]);
            tFrame = img.GetFrameCount(dimentions);
            eFrame = tFrame - 3;
            if (eFrame < 0) eFrame = 0;
        }

        private void OnFrameChangedHandler(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void MovePlayerandBackground()
        {
            if (goLeft)
            {
                if (playerX > 0)
                {
                    playerX -= 6;
                }
                if (background != null && backgroundPosition < 0 && playerX < 100)
                {
                    backgroundPosition += 5;
                    aiX += 5;
                }
            }
            if (goRight)
            {
                if (playerX + (player?.Width ?? 50) < this.ClientSize.Width)
                {
                    playerX += 6;
                }
                if (background != null && backgroundPosition + background.Width > this.ClientSize.Width + 5 && playerX > 650)
                {
                    backgroundPosition -= 5;
                    aiX -= 5;
                }
            }
        }

        private void MovePlayerAnimation(string direction)
        {
            if (direction == "left")
            {
                goLeft = true;
                player = Image.FromFile(GetAsset(playerChar, "backwards"));
            }
            if (direction == "right")
            {
                goRight = true;
                player = Image.FromFile(GetAsset(playerChar, "forwards"));
            }
            directionPressed = true;
            playingAction = false;
            SetUpAnimation(player, out totalFrame, out endFrame);
        }

        private void ResetPlayer()
        {
            player = Image.FromFile(GetAsset(playerChar, "standing"));
            SetUpAnimation(player, out totalFrame, out endFrame);
            num = 0;
            playingAction = false;
        }

        private void ResetAI()
        {
            aiImage = Image.FromFile(GetAsset(aiChar, "standing"));
            SetUpAnimation(aiImage, out aiTotalFrame, out aiEndFrame);
            aiPlayingAction = false;
            aiGoLeft = false;
            aiGoRight = false;
            aiNum = 0;
        }
        
        private void SetAIHit()
        {
            aiImage = Image.FromFile(GetAsset(aiChar, "hit"));
            SetUpAnimation(aiImage, out aiTotalFrame, out aiEndFrame);
            aiGoLeft = false;
            aiGoRight = false;
        }

        private void SetPlayerAction(string filename, int strength)
        {
            player = Image.FromFile(filename);
            actionStrength = strength;
            SetUpAnimation(player, out totalFrame, out endFrame);
            num = 0;
            playingAction = true;
        }

        private void MoveAI(string direction)
        {
            if (direction == "left")
            {
                aiGoLeft = true;
                aiGoRight = false;
                aiImage = Image.FromFile(GetAsset(aiChar, "forwards")); // Flipped because AI is on right
            }
            if (direction == "right")
            {
                aiGoLeft = false;
                aiGoRight = true;
                aiImage = Image.FromFile(GetAsset(aiChar, "backwards"));
            }
            aiPlayingAction = false;
            SetUpAnimation(aiImage, out aiTotalFrame, out aiEndFrame);
        }

        private void SetAIAction(string filename, int strength)
        {
            aiImage = Image.FromFile(filename);
            aiActionStrength = strength;
            SetUpAnimation(aiImage, out aiTotalFrame, out aiEndFrame);
            aiPlayingAction = true;
            aiNum = 0;
            aiGoLeft = false;
            aiGoRight = false;
        }

        private void CheckAIPunchHit()
        {
            if (player == null || aiImage == null || aiMoveTime > 0 || currentMode != GameMode.Playing) return;
            if (playerHealth > 0) {
                int drawAiY = aiY - aiImage.Height + 100;
                int drawPlayerY = playerY - player.Height + 100;
                bool collision = DetectCollision(aiX, drawAiY, aiImage.Width, aiImage.Height, playerX, drawPlayerY, player.Width, player.Height);
                if (collision)
                {
                    playerHealth -= aiActionStrength;
                    if (playerHealth < 0) playerHealth = 0;
                    
                    // Simple logic to prevent continuous damage from same punch
                    aiPlayingAction = false; 
                    ResetAI();
                    
                    if (playerHealth == 0) {
                        currentMode = GameMode.GameOver;
                    }
                }
            }
        }

        private void ShootFireball()
        {
            fireball = Image.FromFile(GetAsset(playerChar, "fireball_final"));
            ImageAnimator.Animate(fireball, this.OnFrameChangedHandler);
            fireballX = playerX + (player?.Width ?? 50) - 50;
            fireballY = playerY - 33;
            shotFireBall = true;
        }

        private void CheckPunchHit()
        {
            if (player == null || aiImage == null || aiMoveTime > 0) return;
            int drawAiY = aiY - aiImage.Height + 100;
            int drawPlayerY = playerY - player.Height + 100;
            bool collision = DetectCollision(playerX, drawPlayerY, player.Width, player.Height, aiX, drawAiY, aiImage.Width, aiImage.Height);
            if (collision && playingAction && num > endFrame / 2.0f)
            {
                aiMoveTime = actionStrength * 2; // stun duration
                aiHealth -= actionStrength;
                SetAIHit();
            }
        }

        private void CheckFireballHit()
        {
            if (fireball == null || aiImage == null || aiMoveTime > 0) return;
            int drawAiY = aiY - aiImage.Height + 100;
            bool collision = DetectCollision(fireballX, fireballY, fireball.Width, fireball.Height, aiX, drawAiY, aiImage.Width, aiImage.Height);
            if (collision)
            {
                aiMoveTime = actionStrength * 2; // stun duration
                aiHealth -= actionStrength;
                SetAIHit();
                shotFireBall = false;
            }
        }

        private bool DetectCollision(int o1X, int o1Y, int o1W, int o1H, int o2X, int o2Y, int o2W, int o2H)
        {
            if (o1X + o1W <= o2X || o1X >= o2X + o2W || o1Y + o1H <= o2Y || o1Y >= o2Y + o2H)
            {
                return false;
            }
            return true;
        }
    }
}
