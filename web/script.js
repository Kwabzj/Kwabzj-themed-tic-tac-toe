const WINNING_LINES = [
  [0, 1, 2], [3, 4, 5], [6, 7, 8], // rows
  [0, 3, 6], [1, 4, 7], [2, 5, 8], // columns
  [0, 4, 8], [2, 4, 6],            // diagonals
];

const NAMES = { X: "Gold Star", O: "Cocoa Pod" };

const PICTURES = {
  X: `<svg viewBox="0 0 100 100"><path fill="#f2b705" stroke="#8a6500" stroke-width="3"
      d="M50 5 61 38 96 38 68 59 79 93 50 72 21 93 32 59 4 38 39 38Z"/></svg>`,
  O: `<svg viewBox="0 0 100 100"><g fill="none" stroke="#5a2a10" stroke-width="4">
      <path fill="#c8642b" d="M50 14C84 28 84 72 50 96 16 72 16 28 50 14Z"/>
      <path d="M50 14V96M50 14C64 36 64 72 50 96M50 14C36 36 36 72 50 96M50 14V3"/></g></svg>`,
};

const boardElement = document.getElementById("board");
const statusElement = document.getElementById("status");
const modeElement = document.getElementById("mode");

let cells, player, timer;

function winningLine() {
  return WINNING_LINES.find(
    ([a, b, c]) => cells[a] && cells[a] === cells[b] && cells[a] === cells[c]
  );
}

function isDraw() {
  return cells.every((cell) => cell) && !winningLine();
}

function isComputerTurn() {
  return modeElement.value === "computer" && player === "O";
}

function makeMove(position) {
  if (cells[position] || winningLine()) return;
  cells[position] = player;

  if (!winningLine() && !isDraw()) {
    player = player === "X" ? "O" : "X";
    if (isComputerTurn()) timer = setTimeout(computerMove, 500);
  }
  draw();
}

function computerMove() {
  const empty = [0, 1, 2, 3, 4, 5, 6, 7, 8].filter((i) => !cells[i]);
  makeMove(empty[Math.floor(Math.random() * empty.length)]);
}

function draw() {
  const line = winningLine();

  squares.forEach((square, i) => {
    square.innerHTML = PICTURES[cells[i]] || "";
    square.disabled = Boolean(cells[i] || line || isComputerTurn());
    square.classList.toggle("win", Boolean(line && line.includes(i)));
    square.setAttribute("aria-label", `Square ${i + 1}: ${NAMES[cells[i]] || "empty"}`);
  });

  if (line) statusElement.textContent = `${NAMES[player]} wins!`;
  else if (isDraw()) statusElement.textContent = "It's a draw!";
  else statusElement.textContent = `${NAMES[player]}'s turn`;
}

function restart() {
  clearTimeout(timer);
  cells = Array(9).fill("");
  player = "X";
  draw();
}

const squares = Array.from({ length: 9 }, (_, i) => {
  const square = document.createElement("button");
  square.className = "square";
  square.addEventListener("click", () => makeMove(i));
  boardElement.append(square);
  return square;
});

document.getElementById("restart").addEventListener("click", restart);
modeElement.addEventListener("change", restart);
restart();
