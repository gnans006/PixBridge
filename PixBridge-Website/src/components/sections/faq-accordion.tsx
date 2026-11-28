import {
  Accordion,
  AccordionContent,
  AccordionItem,
  AccordionTrigger,
} from "@/components/ui/accordion";
import { SectionHeading } from "@/components/sections/section-heading";
import { FAQS } from "@/lib/constants";

export function FaqAccordion() {
  return (
    <section className="mx-auto max-w-3xl px-6 py-28">
      <SectionHeading kicker="FAQ" title="Questions studios ask before switching" />

      <Accordion type="single" collapsible className="mt-14">
        {FAQS.map((faq) => (
          <AccordionItem key={faq.question} value={faq.question}>
            <AccordionTrigger>{faq.question}</AccordionTrigger>
            <AccordionContent>{faq.answer}</AccordionContent>
          </AccordionItem>
        ))}
      </Accordion>
    </section>
  );
}
