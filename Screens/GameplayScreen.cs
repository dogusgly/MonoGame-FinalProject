using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FinalProject.Entities;
using FinalProject.Managers;

namespace FinalProject.Screens
{
    public class GameplayScreen : GameScreen
    {
        private Player _player;
        private List<Enemy> _enemies;
        
        private float _spawnTimer = 0f;
        private float _spawnInterval = 1.5f;
        private Random _random;

       
        private int _score = 0;
        private int _playerHealth = 100; 
        private float _scoreTimer = 0f;  
        private Texture2D _uiTexture; 

    
        private float _gameTimer = 60f; 

        private readonly int[][,] _digits = new int[][,]
        {
            new int[,] { {1,1,1}, {1,0,1}, {1,0,1}, {1,0,1}, {1,1,1} }, // 0
            new int[,] { {0,1,0}, {0,1,0}, {0,1,0}, {0,1,0}, {0,1,0} }, // 1
            new int[,] { {1,1,1}, {0,0,1}, {1,1,1}, {1,0,0}, {1,1,1} }, // 2
            new int[,] { {1,1,1}, {0,0,1}, {1,1,1}, {0,0,1}, {1,1,1} }, // 3
            new int[,] { {1,0,1}, {1,0,1}, {1,1,1}, {0,0,1}, {0,0,1} }, // 4
            new int[,] { {1,1,1}, {1,0,0}, {1,1,1}, {0,0,1}, {1,1,1} }, // 5
            new int[,] { {1,1,1}, {1,0,0}, {1,1,1}, {1,0,1}, {1,1,1} }, // 6
            new int[,] { {1,1,1}, {0,0,1}, {0,0,1}, {0,0,1}, {0,0,1} }, // 7
            new int[,] { {1,1,1}, {1,0,1}, {1,1,1}, {1,0,1}, {1,1,1} }, // 8
            new int[,] { {1,1,1}, {1,0,1}, {1,1,1}, {0,0,1}, {1,1,1} }  // 9
        };

        public override void Update(GameTime gameTime)
        {
            
            
            SoundManager.Instance.UpdateMusic((float)gameTime.ElapsedGameTime.TotalSeconds);

           
            if (_player != null)
            {
                
                _gameTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

                
                if (_gameTimer <= 0f)
                {
                    _gameTimer = 0f; 
                    ScreenManager.Instance.ChangeScreen(new WinScreen()); 
                    return;
                }

                _player.Update(gameTime);

               
                _scoreTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (_scoreTimer >= 1f)
                {
                    _score += 10;
                    _scoreTimer = 0f;
                }

                
                _spawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (_spawnInterval > 0.4f) _spawnInterval -= 0.01f * (float)gameTime.ElapsedGameTime.TotalSeconds;

                if (_spawnTimer >= _spawnInterval)
                {
                    SpawnEnemy(_player.Texture.GraphicsDevice);
                    _spawnTimer = 0f;
                }

             
                for (int i = _enemies.Count - 1; i >= 0; i--)
                {
                    _enemies[i].UpdateTowardsPlayer(gameTime, _player.Position);

                    if (_enemies[i].Bounds.Intersects(_player.Bounds))
                    {
                        _playerHealth -= 20; 
                        _player.TakeDamage(); 
                        SoundManager.Instance.PlayDamageSound(); 

                        _enemies.RemoveAt(i); 

                        if (_playerHealth <= 0)
                        {
                            ScreenManager.Instance.ChangeScreen(new GameOverScreen());
                            return;
                        }
                    }
                }
            }
        }

        private void SpawnEnemy(GraphicsDevice graphicsDevice)
        {
            int edge = _random.Next(4);
            Vector2 spawnPosition = Vector2.Zero;

            switch (edge)
            {
                case 0: spawnPosition = new Vector2(_random.Next(1280), -40); break;
                case 1: spawnPosition = new Vector2(_random.Next(1280), 720); break;
                case 2: spawnPosition = new Vector2(-40, _random.Next(720)); break;
                case 3: spawnPosition = new Vector2(1280, _random.Next(720)); break;
            }

            _enemies.Add(new Enemy(spawnPosition, 130f, graphicsDevice));
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.GraphicsDevice.Clear(Color.DarkBlue);

            if (_player == null)
            {
                _player = new Player(new Vector2(615, 335), 300f, spriteBatch.GraphicsDevice);
                _enemies = new List<Enemy>();
                _random = new Random();
                
                _uiTexture = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
                _uiTexture.SetData(new[] { Color.White });
            }

            foreach (var enemy in _enemies) enemy.Draw(spriteBatch);
            _player.Draw(spriteBatch);

            if (_uiTexture != null)
            {
               
                spriteBatch.Draw(_uiTexture, new Rectangle(20, 20, 200, 25), Color.Black);
                int barWidth = (int)((_playerHealth / 100f) * 200);
                Color healthColor = _playerHealth > 40 ? Color.LimeGreen : Color.Red;
                spriteBatch.Draw(_uiTexture, new Rectangle(20, 20, barWidth, 25), healthColor);

                
                int currentSeconds = (int)Math.Ceiling(_gameTimer);
                DrawRetroNumber(spriteBatch, currentSeconds, new Vector2(240, 20), Color.Cyan); 
             
                DrawRetroNumber(spriteBatch, _score, new Vector2(1150, 20), Color.Gold);
            }
        }

        
        private void DrawRetroNumber(SpriteBatch spriteBatch, int value, Vector2 startPos, Color color)
        {
            string valStr = value.ToString();
            int pixelSize = 5; 
            int digitSpacing = 25; 

            for (int s = 0; s < valStr.Length; s++)
            {
                int digit = valStr[s] - '0'; 
                int[,] map = _digits[digit];

                for (int row = 0; row < 5; row++)
                {
                    for (int col = 0; col < 3; col++)
                    {
                        if (map[row, col] == 1)
                        {
                            float posX = startPos.X + (s * digitSpacing) + (col * pixelSize);
                            float posY = startPos.Y + (row * pixelSize);
                            spriteBatch.Draw(_uiTexture, new Rectangle((int)posX, (int)posY, pixelSize, pixelSize), color);
                        }
                    }
                }
            }
        }
    }
}
