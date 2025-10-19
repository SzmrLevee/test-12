export const notes = [
  { name: "C", colored: false },
  { name: "D", colored: false },
  { name: "E", colored: false },
  { name: "F", colored: false },
  { name: "G", colored: false },
  { name: "A", colored: false },
  { name: "H", colored: false },
];

export const scale = notes.map((item) => item.name);

export type Notes = typeof notes;
