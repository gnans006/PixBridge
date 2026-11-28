"use client";

import * as React from "react";
import { Mail } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { SITE } from "@/lib/constants";

export function DemoForm() {
  const [draftOpened, setDraftOpened] = React.useState(false);

  const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    const form = new FormData(e.currentTarget);
    const subject = encodeURIComponent("PixBridge studio demo request");
    const body = encodeURIComponent([
      `Name: ${form.get("name")}`,
      `Studio: ${form.get("studio")}`,
      `Work email: ${form.get("email")}`,
      `Events per month: ${form.get("events")}`,
      "",
      String(form.get("message") ?? ""),
    ].join("\r\n"));
    setDraftOpened(true);
    window.location.href = `mailto:${SITE.email}?subject=${subject}&body=${body}`;
  };

  return (
    <form onSubmit={handleSubmit} className="glass grid gap-5 rounded-lg p-8 sm:p-10">
      <div className="grid gap-5 sm:grid-cols-2">
        <div>
          <Label htmlFor="name">Full name</Label>
          <Input id="name" name="name" required maxLength={100} placeholder="Ava Thornton" />
        </div>
        <div>
          <Label htmlFor="studio">Studio name</Label>
          <Input id="studio" name="studio" required maxLength={100} placeholder="Thornton & Co. Weddings" />
        </div>
      </div>
      <div className="grid gap-5 sm:grid-cols-2">
        <div>
          <Label htmlFor="email">Work email</Label>
          <Input id="email" name="email" type="email" required maxLength={254} placeholder="ava@thorntonweddings.com" />
        </div>
        <div>
          <Label htmlFor="events">Events per month</Label>
          <Input id="events" name="events" inputMode="numeric" maxLength={12} placeholder="4" />
        </div>
      </div>
      <div>
        <Label htmlFor="message">What are you hoping to solve?</Label>
        <Textarea id="message" name="message" maxLength={500} placeholder="Guest photo retrieval, branded delivery, team roles…" />
      </div>
      <Button type="submit" size="lg" className="mt-2">
        <Mail size={17} /> Open email draft
      </Button>
      <p role="status" className="text-center text-sm text-ink-muted">
        {draftOpened ? "Nothing has been sent yet. Send the draft in your email app, or email " : "This opens a draft in your email app. You can also email "}
        <a className="text-violet-200 underline" href={`mailto:${SITE.email}`}>{SITE.email}</a>.
      </p>
    </form>
  );
}
