// The card at the top of the page. The password is fake and fixed: a web page is no place to type a real one.
const password = 'Fake-Password-123!';
const length = 24;
const empty = new Set([3, 8]);

// Same names and colors as Card/CardTheme.cs: ink, accent, paper.
const themes = {
  'Sunset': ['#4A1533', '#9A2440', '#FCE6DA'],
  'Ocean': ['#0B2B45', '#0F5E8C', '#E1F1F6'],
  'Forest': ['#16301F', '#2B6A45', '#E9F2DF'],
  'City night': ['#1E1B4B', '#5140A8', '#E9E7F8'],
  'Desert': ['#3F2412', '#A0480F', '#FBEBCB'],
  'Snowy peaks': ['#1F2D3A', '#4A6178', '#EDF1F5'],
  'Space': ['#06302F', '#0B6E6B', '#DDF2EE'],
  'Balloons': ['#3B2A00', '#7A5C00', '#FFF6CC'],
  'Tulips': ['#4A0F33', '#B0256B', '#FDE7F1'],
  'Mosaic': ['#1C1C1C', '#444444', '#F1EFEB'],
};

const back = document.getElementById('card-back');
const front = document.getElementById('card-front');
const status = document.getElementById('status');

function element(tag, className, parent, text = '') {
  const node = document.createElement(tag);
  node.className = className;
  node.textContent = text;
  parent.append(node);
  return node;
}

function field(label, value, left, width) {
  const node = element('div', 'field', back);
  node.style.left = `calc(${left} * var(--u))`;
  node.style.width = `calc(${width} * var(--u))`;
  element('b', '', node, label);
  node.append(value);
}

function showStatus() {
  const boxes = [...empty].sort((a, b) => a - b);
  if (boxes.length === 0) {
    status.textContent = 'The whole password is on the card. Select a box to leave it empty.';
  } else if (boxes.length === password.length) {
    status.textContent = 'Every box is empty, so you memorize the whole password.';
  } else {
    const list = new Intl.ListFormat('en-GB', { type: 'conjunction' }).format(boxes.map(String));
    status.textContent = `You memorize ${boxes.length === 1 ? 'the character in box' : `the ${boxes.length} characters in boxes`} ${list}. Select any box to empty it or fill it.`;
  }
}

function drawBox(node, number) {
  const character = password[number - 1];
  const printed = !empty.has(number);
  node.firstChild.textContent = printed ? character : '';
  node.classList.toggle('capital', printed && /[A-Z]/.test(character));
  node.setAttribute('aria-pressed', String(!printed));
}

function drawBack() {
  back.textContent = '';
  field('Hint', 'Fake password, just a demo', 54, 540);
  field('Changed', '31 Dec 2026', 630, 288);
  for (let number = 1; number <= length; number++) {
    const used = number <= password.length;
    const node = element(used ? 'button' : 'span', 'box', back);
    element('i', '', node);
    node.style.left = `calc(${49.5 + (number - 1) % 12 * 72.75} * var(--u))`;
    node.style.top = `calc(${number <= 12 ? 186 : 336} * var(--u))`;
    if (!used) continue;
    node.type = 'button';
    node.setAttribute('aria-label', `Leave box ${number} empty, character ${password[number - 1]}`);
    node.addEventListener('click', () => {
      if (!empty.delete(number)) empty.add(number);
      drawBox(node, number);
      showStatus();
    });
    drawBox(node, number);
  }
  element('div', 'key', back, 'Filled dot = capital letter');
}

const picture = name => `images/theme-${name.toLowerCase().replaceAll(' ', '-')}.svg`;

function useTheme(name) {
  const [ink, accent, paper] = themes[name];
  const style = document.documentElement.style;
  style.setProperty('--ink', ink);
  style.setProperty('--accent', accent);
  style.setProperty('--paper', paper);
  front.src = picture(name);
  front.alt = `Front of the card, with the ${name} picture`;
}

function drawThemes() {
  const list = document.getElementById('themes');
  for (const name of Object.keys(themes)) {
    const label = element('label', '', list);
    label.title = name;
    const input = element('input', '', label);
    input.type = 'radio';
    input.name = 'theme';
    input.autocomplete = 'off';
    input.checked = name === 'Sunset';
    input.addEventListener('change', () => useTheme(name));
    const image = element('img', '', label);
    image.src = picture(name);
    image.alt = name;
    image.width = 972;
    image.height = 612;
  }
}

drawBack();
drawThemes();
showStatus();
document.getElementById('controls').hidden = false;
