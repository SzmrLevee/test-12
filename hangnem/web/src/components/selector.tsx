import type React from "react";
import { notes } from "~/constants/notes";

export const Selector: React.FC<{
  value: string;
  onChange: React.Dispatch<React.SetStateAction<string>>;
}> = ({ value, onChange }) => (
  <div className="flex flex-col gap-2 border p-4">
    <label htmlFor="note">Hangnem:</label>

    <select
      className="rounded border p-2"
      name="note"
      id="note"
      value={value}
      onChange={(e) => onChange(e.target.value)}
    >
      {notes.map((note) => (
        <option key={note.name} value={note.name}>
          {note.name}
        </option>
      ))}
    </select>
  </div>
);
