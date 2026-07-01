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
  private customers: Customer[] | null = null;
  private readonly resultsByTerm = new Map<string, Customer[]>();

  constructor(private readonly service: CustomerService) {}

  onChange(term: string, render: (customers: Customer[]) => void): void {
    const normalized = term.trim().toLowerCase();
    const search = (customers: Customer[]) => {
      if (!this.resultsByTerm.has(normalized)) {
        const matches = customers
          .filter(customer => `${customer.name} ${customer.email} ${customer.territory}`.toLowerCase().includes(normalized))
          .slice(0, 25);
        this.resultsByTerm.set(normalized, matches);
      }

      render(this.resultsByTerm.get(normalized) ?? []);
    };

    if (this.customers) {
      search(this.customers);
      return;
    }

    this.service.fetchAll(customers => {
      this.customers = customers;
      search(customers);
    });
  }
}
