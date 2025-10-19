import type React from "react";
import { type Notes } from "~/constants/notes";
import { cn } from "~/lib/utils";

export const Piano: React.FC<{ notes: Notes }> = ({ notes }) => (
  <div className="grid grid-cols-7 gap-2" id="keys">
    {notes.map((note) => (
      <div
        key={note.name}
        id={note.name}
        className={cn(
          "grid h-64 place-content-center border",
          note.colored ? "bg-black text-white" : "bg-white text-black",
        )}
      >
        {note.name}
      </div>
    ))}
  </div>
);
