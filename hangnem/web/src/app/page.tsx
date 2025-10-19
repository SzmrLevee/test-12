"use client";
import { useState, useEffect } from "react";
import { Selector } from "~/components/selector";
import { Piano } from "~/components/piano";
import { notes as defaultNotes, scale } from "~/constants/notes";

const Page = () => {
  const [note, setNote] = useState("C");
  const [notes, setNotes] = useState(defaultNotes);

  useEffect(() => {
    const noteIndex = scale.findIndex((n) => n === note);

    const chordNotes = [0, 2, 4].map(
      (step) => scale[(noteIndex + step) % scale.length],
    );

    const newNotes = defaultNotes.map((n) => ({
      ...n,
      colored: chordNotes.includes(n.name),
    }));

    setNotes(newNotes);
  }, [note]);

  return (
    <main className="mx-auto flex max-w-3xl flex-col gap-8 p-8">
      <Selector value={note} onChange={setNote} />
      <Piano notes={notes} />
    </main>
  );
};

export default Page;
