using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Snake;
namespace FrontEnd
{
    public class ScoreAndLivesSprite : DrawableGameComponent
    {
        private ScoreAndLives scoreboard;
        private SpriteBatch spriteBatch;
        private SpriteFont font;
        private Game1 game;
        private bool noMoreLives = false;

        public ScoreAndLivesSprite(Game1 game) : base(game)
        {
            this.game = game;
            this.scoreboard = game.gs.ScoreAndLives;
        }

        public override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            font = game.Content.Load<SpriteFont>("Font");
            //imageScoreboard = game.Content.Load<Texture2D>(""/*<--Image name*/);
            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {
            //check keyboard input
            base.Update(gameTime);
        }

        public void gameOver()
        {
            this.noMoreLives = true;
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            //spriteBatch.Draw(imageScoreboard, new Vector2(scoreboard.BoundingBox.X, scoreboard.BoundingBox.Y), Color.White);
            if (!noMoreLives)
            {
                spriteBatch.DrawString(font, "Score: " + scoreboard.Score + "\n" +
                "Lives: " + scoreboard.Lives, new Vector2(0, 0), Color.Black);
            } else
            {
                spriteBatch.DrawString(font, "GAME OVER", new Vector2(0, 0), Color.Black);
            }
            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
