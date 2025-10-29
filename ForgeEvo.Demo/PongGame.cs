using ForgeEvo.Core.Engine;
using ForgeEvo.Core.Graphics;
using ForgeEvo.Core.Math;

namespace ForgeEvo.Demo;

public class PongSpriteGame() : Game(title: "Pong Sprite Demo")
{
    private const float BallSpeed = 300;
    private const float PaddleSpeed = 400;

    private readonly Color _backgroundColor = Color.Black;

    private Vector2D _ballDirection;

    private Image _ballImage;
    private Image _playerPaddleImage1;
    private Image _playerPaddleImage2;

    protected override void Initialize()
    {
        const string ballSourcePath = "Assets/Images/ball.png";
        const string paddleSourcePath = "Assets/Images/paddle.png";

        _ballDirection = new Vector2D(0.5F, 0.5F).Normal();

        _ballImage = new(new Sprite(ballSourcePath), Vector2D.Zero, Vector2D.One);
        _ballImage.Position = new(
            Display.Size.Width / 2F - _ballImage.Size.Width, Display.Size.Height / 2F - _ballImage.Size.Height
        );

        Sprite paddleSprite = new(paddleSourcePath);

        _playerPaddleImage1 = new(paddleSprite, Vector2D.Zero, new(0.5F, 2F));
        _playerPaddleImage1.Position = new(20F, (Display.Size.Height - _playerPaddleImage1.Size.Height) / 2F);

        _playerPaddleImage2 = new(paddleSprite, Vector2D.Zero, new(0.5F, 2F));
        _playerPaddleImage2.Position = new(
            Display.Size.Width - (_playerPaddleImage2.Size.Width + 20F),
            (Display.Size.Height - _playerPaddleImage2.Size.Height) / 2F
        );
    }

    protected override void Update(float deltaTime)
    {
        if (InputHandler.IsKeyPressed(Key.Escape))
        {
            Console.WriteLine("Escape pressed, quitting...");
            Environment.Exit(0);
        }

        _ballImage.Position += _ballDirection * BallSpeed * deltaTime;

        ResolvePaddleMovement(deltaTime);

        ResolvePaddleBounds();
        ResolveBallBounds();

        ResolveCollisions();
    }

    protected override void Render()
    {
        _ballImage.Enqueue();
        _playerPaddleImage1.Enqueue();
        _playerPaddleImage2.Enqueue();

        Display.Render(_backgroundColor);
    }

    private void ResolvePaddleMovement(float deltaTime)
    {
        if (InputHandler.IsKeyDown(Key.W))
            _playerPaddleImage1.Position += Vector2D.Up * PaddleSpeed * deltaTime;

        if (InputHandler.IsKeyDown(Key.S))
            _playerPaddleImage1.Position += Vector2D.Down * PaddleSpeed * deltaTime;

        if (InputHandler.IsKeyDown(Key.Up))
            _playerPaddleImage2.Position += Vector2D.Up * PaddleSpeed * deltaTime;

        if (InputHandler.IsKeyDown(Key.Down))
            _playerPaddleImage2.Position += Vector2D.Down * PaddleSpeed * deltaTime;
    }

    private void ResolvePaddleBounds()
    {
        if (_playerPaddleImage1.Position.Y < 0)
            _playerPaddleImage1.Position.Y = 0;

        if (_playerPaddleImage1.Position.Y + _playerPaddleImage1.Size.Height > Display.Size.Height)
            _playerPaddleImage1.Position.Y = Display.Size.Height - _playerPaddleImage1.Size.Height;

        if (_playerPaddleImage2.Position.Y < 0)
            _playerPaddleImage2.Position.Y = 0;

        if (_playerPaddleImage2.Position.Y + _playerPaddleImage2.Size.Height > Display.Size.Height)
            _playerPaddleImage2.Position.Y = Display.Size.Height - _playerPaddleImage2.Size.Height;
    }

    private void ResolveBallBounds()
    {
        if (_ballImage.Position.X < 0 || _ballImage.Position.X + _ballImage.Size.Width > Display.Size.Width)
        {
            if (_ballImage.Position.X < 0)
            {
                _ballDirection.Reflect(Vector2D.Right);
                Console.WriteLine("Player 2 point!");
            }

            else
            {
                _ballDirection.Reflect(Vector2D.Left);
                Console.WriteLine("Player 1 point!");
            }

            _ballImage.Position = new(
                Display.Size.Width / 2F - _ballImage.Size.Width, Display.Size.Height / 2F - _ballImage.Size.Height
            );
        }

        if (_ballImage.Position.Y < 0)
            _ballDirection.Reflect(Vector2D.Down);

        else if (_ballImage.Position.Y + _ballImage.Size.Height > Display.Size.Height)
            _ballDirection.Reflect(Vector2D.Up);
    }

    private void ResolveCollisions()
    {
        float ballLeft = _ballImage.Position.X;
        float player1PaddleRight = _playerPaddleImage1.Position.X + _playerPaddleImage1.Size.Width;

        if (ballLeft <= player1PaddleRight)
        {
            float paddleTop = _playerPaddleImage1.Position.Y;
            float paddleBottom = _playerPaddleImage1.Position.Y + _playerPaddleImage1.Size.Height;

            float ballTop = _ballImage.Position.Y;
            float ballBottom = _ballImage.Position.Y + _ballImage.Size.Height;

            if (ballTop >= paddleTop && ballBottom <= paddleBottom)
            {
                _ballImage.Position.X = player1PaddleRight + 5;
                _ballDirection.Reflect(Vector2D.Right);
            }
        }

        float ballRight = _ballImage.Position.X + _ballImage.Size.Width;
        float player2PaddleLeft = _playerPaddleImage2.Position.X;

        if (ballRight >= player2PaddleLeft)
        {
            float paddleTop = _playerPaddleImage2.Position.Y;
            float paddleBottom = _playerPaddleImage2.Position.Y + _playerPaddleImage2.Size.Height;

            float ballTop = _ballImage.Position.Y;
            float ballBottom = _ballImage.Position.Y + _ballImage.Size.Height;

            if (ballTop >= paddleTop && ballBottom <= paddleBottom)
            {
                _ballImage.Position.X = player2PaddleLeft - (_ballImage.Size.Width + 5);
                _ballDirection.Reflect(Vector2D.Left);
            }
        }
    }
}

public class PongShapeGame() : Game(title: "Pong Shape Game")
{
    private const float BallSpeed = 300;
    private const float PaddleSpeed = 400;

    private readonly Color _backGroundColor = Color.Black;

    private Circle _ball;

    private Vector2D _ballDirection;
    private Rectangle _playerPaddle1;
    private Rectangle _playerPaddle2;

    protected override void Initialize()
    {
        _ballDirection = new Vector2D(0.5F, 0.5F).Normal();

        _ball = new(
            new(Display.Size.Width / 2F, Display.Size.Height / 2F), 32F, Color.PureRed
        );

        Size2D paddleSize = new(32F, 128F);
        _playerPaddle1 = new(new(20F, (Display.Size.Height - paddleSize.Height) / 2F), paddleSize, Color.PureGreen);
        _playerPaddle2 = new(
            new(Display.Size.Width - (paddleSize.Width + 20F), (Display.Size.Height - paddleSize.Height) / 2F),
            paddleSize, Color.PureBlue
        );
    }

    protected override void Update(float deltaTime)
    {
        if (InputHandler.IsKeyPressed(Key.Escape))
        {
            Console.WriteLine("Escape pressed, quitting...");
            Environment.Exit(0);
        }

        _ball.Center += _ballDirection * BallSpeed * deltaTime;
        ResolvePaddleMovement(deltaTime);

        ResolveBallBounds();
        ResolvePaddleBounds();

        ResolveCollisions();
    }

    protected override void Render()
    {
        _ball.Enqueue();
        _playerPaddle1.Enqueue();
        _playerPaddle2.Enqueue();

        Display.Render(_backGroundColor);
    }

    private void ResolvePaddleMovement(float deltaTime)
    {
        if (InputHandler.IsKeyDown(Key.W))
            _playerPaddle1.TopLeft += Vector2D.Up * PaddleSpeed * deltaTime;

        if (InputHandler.IsKeyDown(Key.S))
            _playerPaddle1.TopLeft += Vector2D.Down * PaddleSpeed * deltaTime;

        if (InputHandler.IsKeyDown(Key.Up))
            _playerPaddle2.TopLeft += Vector2D.Up * PaddleSpeed * deltaTime;

        if (InputHandler.IsKeyDown(Key.Down))
            _playerPaddle2.TopLeft += Vector2D.Down * PaddleSpeed * deltaTime;
    }

    private void ResolveBallBounds()
    {
        (Vector2D topLeft, Vector2D bottomRight) boundingBox = _ball.Geometry.BoundingBox;

        if (boundingBox.topLeft.X < 0 || boundingBox.bottomRight.X > Display.Size.Width)
        {
            Console.WriteLine(boundingBox.topLeft.X < 0 ? "Player 2 point!" : "Player 1 point!");
            _ball.Center = new(Display.Size.Width / 2F, Display.Size.Height / 2F);
        }

        if (boundingBox.topLeft.Y < 0)
        {
            _ball.TopLeft = new(boundingBox.topLeft.X, 0);
            _ballDirection.Reflect(Vector2D.Down);
        }

        else if (boundingBox.bottomRight.Y > Display.Size.Height)
        {
            _ball.TopLeft = new(boundingBox.topLeft.X, Display.Size.Height - _ball.Radius * 2F);
            _ballDirection.Reflect(Vector2D.Up);
        }
    }

    private void ResolvePaddleBounds()
    {
        if (_playerPaddle1.TopLeft.Y < 0)
            _playerPaddle1.TopLeft = new(_playerPaddle1.TopLeft.X, 0);

        else if (_playerPaddle1.TopLeft.Y + _playerPaddle1.Size.Height > Display.Size.Height)
            _playerPaddle1.TopLeft = new(_playerPaddle1.TopLeft.X, Display.Size.Height - _playerPaddle1.Size.Height);

        if (_playerPaddle2.TopLeft.Y < 0)
            _playerPaddle2.TopLeft = new(_playerPaddle2.TopLeft.X, 0);

        else if (_playerPaddle2.TopLeft.Y + _playerPaddle2.Size.Height > Display.Size.Height)
            _playerPaddle2.TopLeft = new(_playerPaddle2.TopLeft.X, Display.Size.Height - _playerPaddle2.Size.Height);
    }

    private void ResolveCollisions()
    {
        (Vector2D ballTopLeft, Vector2D ballBottomRight) = _ball.Geometry.BoundingBox;
        (Vector2D paddle1TopLeft, Vector2D paddle1BottomRight) = _playerPaddle1.Geometry.BoundingBox;
        (Vector2D paddle2TopLeft, Vector2D paddle2BottomRight) = _playerPaddle2.Geometry.BoundingBox;

        if (ballTopLeft.X <= paddle1BottomRight.X)
            if (ballTopLeft.Y >= paddle1TopLeft.Y && ballBottomRight.Y <= paddle1BottomRight.Y)
            {
                _ball.TopLeft = new(paddle1BottomRight.X + 5, ballTopLeft.Y);
                _ballDirection.Reflect(Vector2D.Right);
            }

        if (ballBottomRight.X >= paddle2TopLeft.X)
            if (ballTopLeft.Y >= paddle2TopLeft.Y && ballBottomRight.Y <= paddle2BottomRight.Y)
            {
                _ball.TopLeft = new(paddle2TopLeft.X - _ball.Radius * 2F, ballTopLeft.Y);
                _ballDirection.Reflect(Vector2D.Left);
            }
    }
}