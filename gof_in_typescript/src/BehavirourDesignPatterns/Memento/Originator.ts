import { Memento } from "./Editor.js";
  
export class Originator {
  private state: string;

  constructor() {
    this.state = "";
  }

  public setState(state: string): void {
    this.state = state;
  }

  public getState(): string {
    return this.state;
  }

  public save(): Memento {
    return new Memento(this.state);
  }

  public restore(memento: Memento): void {
    this.state = memento.getState();
  }
}
