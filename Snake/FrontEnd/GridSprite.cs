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

namespace FrontEnd
{
    public class GridSprite : DrawableGameComponent
    {
        private Grid grid = new Grid();

        private SpriteBatch spriteBatch;
        private Texture2D imageGrid;
        private Game1 game;

        private KeyboardState oldState;
        private int counter;
        private int threshold;

        public GridSprite(Game1 game) : base(game)
        {
            this.game = game;
        }

        public override void Initialize()
        {
            oldState = Keyboard.GetState();
            threshold = 6;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            imageGrid = game.Content.Load<Texture2D>(""/*<--Image name*/);
            base.LoadContent();
            grid = new Grid(imageGrid.Width, imageGrid.Height, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height, 5);
        }

        public override void Update(GameTime gameTime)
        {
            //check keyboard input
            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            spriteBatch.Draw(imageGrid, new Vector2(grid.BoundingBox.X, grid.BoundingBox.Y), Color.White);
            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
