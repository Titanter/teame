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

/* To-do:
 * - Find and add sprites(content) to ALL sprite classes.
 * - Figure out why FrontEnd can't use SnakeBackend properly
 * - Check what's missing for Game1
 * - Work on the sprite classes
 * */


namespace FrontEnd
{
    public class CaterpillarSprite : DrawableGameComponent
    {
        private Caterpillar caterpillar = new Caterpillar();

        private SpriteBatch spriteBatch;
        private Texture2D imageCaterpillar;
        private Game1 game;

        private KeyboardState oldState;
        private int counter;
        private int threshold;

        public CaterpillarSprite(Game1 game) : base(game)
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
            imageCaterpillar = game.Content.Load<Texture2D>(""/*<--Image name*/);
            base.LoadContent();
            caterpillar = new Caterpillar(imageCaterpillar.Width, imageCaterpillar.Height, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height, 5);
        }

        public override void Update(GameTime gameTime)
        {
            //check keyboard input
            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            spriteBatch.Draw(imageCaterpillar, new Vector2(caterpillar.BoundingBox.X, caterpillar.BoundingBox.Y), Color.White);
            spriteBatch.End();
            base.Draw(gameTime);
        }

    }
}
