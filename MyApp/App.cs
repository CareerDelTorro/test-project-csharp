namespace MyApp;

public class App
{
    static void Main(string[] args)
    {
        int result = AddNumbers(5, 12);
        Console.WriteLine(result);


        // ["SnakeGame", "move", "move", "move", "move", "move", "move"]
        // [[3, 2, [[1, 2], [0, 1]]], ["R"], ["D"], ["R"], ["U"], ["L"], ["U"]]
        // var input = [[3, 3, [[2, 0], [0, 0], [0, 2], [0, 1], [2, 2], [0, 1]]],
        // ["D"], ["D"], ["R"], ["U"], ["U"], ["L"], ["D"], ["R"], ["R"], ["U"], ["L"], ["L"], ["D"], ["R"], ["U"]];
        // var input = [[3, 3, [[0, 1], [0, 2], [1, 2], [2, 2], [2, 1], [2, 0], [1, 0]]]];
        string[][] moves = [["R"], ["R"], ["D"], ["D"], ["L"], ["L"], ["U"], ["U"], ["R"], ["R"], ["D"], ["D"], ["L"], ["L"], ["U"], ["R"], ["U"], ["L"], ["D"]];

        SnakeGame sg = new SnakeGame(3, 3, [[0, 1], [0, 2], [1, 2], [2, 2], [2, 1], [2, 0], [1, 0]]);


        foreach (string[] move in moves)
        {
            Console.Write(sg.Move(move[0]));
        }
        //     Console.Write(sg.Move("D"));
        // Console.Write(sg.Move("D"));
        // Console.Write(sg.Move("R"));
        // Console.Write(sg.Move("U"));
        // Console.Write(sg.Move("U"));
        // Console.Write(sg.Move("L"));
        // Console.Write(sg.Move("D"));
        // Console.Write(sg.Move("R"));
        // Console.Write(sg.Move("R"));
        // Console.Write(sg.Move("U"));
        // Console.Write(sg.Move("L"));
        // Console.Write(sg.Move("L"));
        // Console.Write(sg.Move("D"));
        // Console.Write(sg.Move("R"));
        // Console.Write(sg.Move("U"));



        // Console.WriteLine(sg.Move("R"));
        // Console.WriteLine(sg.Move("R"));
        // Console.WriteLine(sg.Move("R"));
        // Console.WriteLine(sg.Move("R"));
        // Console.WriteLine(sg.Move("R"));


        // Console.WriteLine(sg.Move("D"));
        // Console.WriteLine(sg.Move("U"));
        // Console.WriteLine(sg.Move("U"));
        // Console.WriteLine(sg.Move("U"));
        // Console.WriteLine(sg.Move("U"));
    }

    static public int AddNumbers(int a, int b)
    {
        return a + b;
    }


}

public class SnakeGame
{
    private HashSet<Tuple<int, int>> snakeOccupied = [];
    private SnakePart head;
    private SnakePart tail;

    private Tuple<int, int> foodOccupied = new Tuple<int, int>(-1, -1);
    private Queue<int[]> foodQueue = [];

    private int maxHeight = 0;
    private int maxWidth = 0;

    private int score = 0;


    public SnakeGame(int width, int height, int[][] food)
    {
        // init grid
        maxHeight = height - 1;
        maxWidth = width - 1;

        // init food system
        foodQueue = new(food);
        SpawnFood();

        // init snake
        head = new SnakePart
        {
            PrevSnakePart = null,
            NextSnakePart = null,
            FollowMove = null,
            NewFollowMove = null,
            Coords = new Tuple<int, int>(0, 0),
        };
        tail = head;
        snakeOccupied.Add(head.Coords);
    }

    public int Move(string direction)
    {
        if (score == 6 || score == 7)
        {
            Console.Write("");
        }
        // check if out of bounds and stepped on the non-tail snake
        switch (direction)
        {
            case nameof(Direction.U):
                Tuple<int, int> newCoords = new Tuple<int, int>(head.Coords.Item1, head.Coords.Item2 - 1);
                if (newCoords.Item2 < 0) { return -1; }
                if (snakeOccupied.Contains(newCoords) && !newCoords.Equals(tail.Coords)) { return -1; }
                head.FollowMove = Direction.U;
                break;
            case nameof(Direction.D):
                Tuple<int, int> newCoords2 = new Tuple<int, int>(head.Coords.Item1, head.Coords.Item2 + 1);
                if (newCoords2.Item2 > maxHeight) { return -1; }
                if (snakeOccupied.Contains(newCoords2) && !newCoords2.Equals(tail.Coords)) { return -1; }
                head.FollowMove = Direction.D;
                break;
            case nameof(Direction.L):
                Tuple<int, int> newCoords3 = new Tuple<int, int>(head.Coords.Item1 - 1, head.Coords.Item2);
                if (newCoords3.Item1 < 0) { return -1; }
                if (snakeOccupied.Contains(newCoords3) && !newCoords3.Equals(tail.Coords)) { return -1; }
                head.FollowMove = Direction.L;
                break;
            case nameof(Direction.R):
                Tuple<int, int> newCoords4 = new Tuple<int, int>(head.Coords.Item1 + 1, head.Coords.Item2);
                if (newCoords4.Item1 > maxWidth) { return -1; }
                if (snakeOccupied.Contains(newCoords4) && !newCoords4.Equals(tail.Coords)) { return -1; }
                head.FollowMove = Direction.R;
                break;
        }

        // move the snake
        MoveAllSnakeParts();

        if (head.Coords.Equals(foodOccupied))
        {
            EatFood();
        }

        return score;
    }

    private void MoveAllSnakeParts()
    {
        SnakePart? currentPart = head;
        do
        {
            Direction? direction = currentPart.FollowMove;
            switch (direction)
            {
                case Direction.U:
                    snakeOccupied.Remove(currentPart.Coords);
                    currentPart.Coords = new Tuple<int, int>(currentPart.Coords.Item1, currentPart.Coords.Item2 - 1);
                    snakeOccupied.Add(currentPart.Coords);
                    if (currentPart.NextSnakePart != null)
                    {
                        currentPart.NextSnakePart.FollowMove = currentPart.NextSnakePart.NewFollowMove;
                        currentPart.NextSnakePart.NewFollowMove = Direction.U;
                    }
                    break;
                case Direction.D:
                    snakeOccupied.Remove(currentPart.Coords);
                    currentPart.Coords = new Tuple<int, int>(currentPart.Coords.Item1, currentPart.Coords.Item2 + 1);
                    snakeOccupied.Add(currentPart.Coords);
                    if (currentPart.NextSnakePart != null)
                    {
                        currentPart.NextSnakePart.FollowMove = currentPart.NextSnakePart.NewFollowMove;
                        currentPart.NextSnakePart.NewFollowMove = Direction.D;
                    }
                    break;
                case Direction.L:
                    snakeOccupied.Remove(currentPart.Coords);
                    currentPart.Coords = new Tuple<int, int>(currentPart.Coords.Item1 - 1, currentPart.Coords.Item2);
                    snakeOccupied.Add(currentPart.Coords);
                    if (currentPart.NextSnakePart != null)
                    {
                        currentPart.NextSnakePart.FollowMove = currentPart.NextSnakePart.NewFollowMove;
                        currentPart.NextSnakePart.NewFollowMove = Direction.L;
                    }
                    break;
                case Direction.R:
                    snakeOccupied.Remove(currentPart.Coords);
                    currentPart.Coords = new Tuple<int, int>(currentPart.Coords.Item1 + 1, currentPart.Coords.Item2);
                    snakeOccupied.Add(currentPart.Coords);
                    if (currentPart.NextSnakePart != null)
                    {
                        currentPart.NextSnakePart.FollowMove = currentPart.NextSnakePart.NewFollowMove;
                        currentPart.NextSnakePart.NewFollowMove = Direction.R;
                    }
                    break;
            }
            currentPart = currentPart.NextSnakePart;
        }
        while (currentPart != null);
    }

    private void EatFood()
    {
        foodOccupied = new(-1, -1);
        GrowSnake();
        SpawnFood();
    }

    private void SpawnFood()
    {
        if (foodQueue.Count > 0)
        {
            int[] nextFood = foodQueue.Dequeue();
            foodOccupied = new(nextFood[1], nextFood[0]);
            // if the food spawns under the snake, eat it immediately
            // if (snakeOccupied.Contains(foodOccupied))
            // {
            //     EatFood();
            // }
        }
    }

    private void GrowSnake()
    {
        SnakePart newSnakeTail = new SnakePart
        {
            NextSnakePart = null,
            PrevSnakePart = tail,
            FollowMove = null, // keep the tail in place for one cycle
            Coords = tail.Coords,
        };
        tail.NextSnakePart = newSnakeTail;
        tail = newSnakeTail;

        score++;
    }

    private enum Direction
    {
        U, D, L, R
    }

    private class SnakePart
    {
        public SnakePart? PrevSnakePart;
        public SnakePart? NextSnakePart;
        public Direction? FollowMove;
        public Direction? NewFollowMove;

        public Tuple<int, int> Coords = new Tuple<int, int>(-1, -1);
    }
}
