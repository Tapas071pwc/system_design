import { Memento } from "./Editor.js";

export class Caretaker {
  history: Memento[];

  constructor() {
    this.history = [];
  }
}