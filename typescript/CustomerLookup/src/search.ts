export type Customer = {
  id: number;
  name: string;
  email: string;
  territory: string;
};

export type CustomerService = {
  fetchCount: number;
  fetchAll(callback: (customers: Customer[]) => void): void;
};

export function createCustomerService(count: number): CustomerService {
  const customers = Array.from({ length: count }, (_, index) => {
    const id = index + 1;
    return {
      id,
      name: `Customer ${String(id).padStart(6, "0")}`,
      email: `customer${id}@example.test`,
      territory: `T-${id % 12}`
    };
  });

  return {
    fetchCount: 0,
    fetchAll(callback: (customers: Customer[]) => void) {
      this.fetchCount++;
      const copy = customers.map(customer => ({ ...customer }));
      callback(copy);
    }
  };
}

export class CustomerSearchBox {
  constructor(private readonly service: CustomerService) {}

  onChange(term: string, render: (customers: Customer[]) => void): void {
    this.service.fetchAll(customers => {
      const normalized = term.trim().toLowerCase();
      const matches: Customer[] = [];

      customers.forEach(customer => {
        const inspect = (candidate: Customer, done: (matched: boolean) => void) => {
          const haystack = `${candidate.name} ${candidate.email} ${candidate.territory}`.toLowerCase();
          done(haystack.includes(normalized));
        };

        inspect(customer, matched => {
          if (matched) {
            matches.push(customer);
          }
        });
      });

      render(matches.slice(0, 25));
    });
  }
}
