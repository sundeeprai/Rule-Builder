import React, { useMemo } from 'react';
import {
  useReactTable,
  getCoreRowModel,
  flexRender,
  createColumnHelper,
} from '@tanstack/react-table';

import { Transaction, useTransactions, useResetTransactions } from './queries/TransactionQueries';

type DisplayTransaction = {
  id: number;
  market: string;
  transactionType: string;
  transactionDate: string;
  reference1: string;
  reference2: string;
  reference3: string;
  reference4: string;
  reference5: string;
  created: string;
};

const columnHelper = createColumnHelper<DisplayTransaction>();

const TransactionsTable: React.FC = () => {
  const { data: transactions = [], isLoading, error } = useTransactions();
  const resetTransactions = useResetTransactions();

  const handleResetTransactions = () => {
    if (window.confirm('Are you sure you want to reset all transactions? This will reload sample data.')) {
      resetTransactions.mutate(undefined, {
        onSuccess: () => {
          alert('Transactions reset successfully!');
        },
        onError: (error) => {
          alert(`Error resetting transactions: ${error.message}`);
        },
      });
    }
  };

  const displayData: DisplayTransaction[] = useMemo(() => {
    return transactions.map((transaction: Transaction) => ({
      id: transaction.id || 0,
      market: transaction.market || '',
      transactionType: transaction.transactionType || '',
      transactionDate: transaction.transactionDate || '',
      reference1: transaction.reference1 || '',
      reference2: transaction.reference2 || '',
      reference3: transaction.reference3 || '',
      reference4: transaction.reference4 || '',
      reference5: transaction.reference5 || '',
      created: transaction.createAt || new Date().toISOString(),
    }));
  }, [transactions]);

  const columns = useMemo(
    () => [
      columnHelper.accessor('id', {
        header: 'ID',
        cell: (info) => info.getValue(),
      }),
      columnHelper.accessor('market', {
        header: 'Market',
        cell: (info) => info.getValue(),
      }),
      columnHelper.accessor('transactionType', {
        header: 'Transaction Type',
        cell: (info) => info.getValue(),
      }),
      columnHelper.accessor('transactionDate', {
        header: 'Transaction Date',
        cell: (info) => new Date(info.getValue()).toLocaleDateString(),
      }),
      columnHelper.accessor('reference1', {
        header: 'Reference 1',
        cell: (info) => info.getValue() || '-',
      }),
      columnHelper.accessor('reference2', {
        header: 'Reference 2',
        cell: (info) => info.getValue() || '-',
      }),
      columnHelper.accessor('reference3', {
        header: 'Reference 3',
        cell: (info) => info.getValue() || '-',
      }),
      columnHelper.accessor('reference4', {
        header: 'Reference 4',
        cell: (info) => info.getValue() || '-',
      }),
      columnHelper.accessor('reference5', {
        header: 'Reference 5',
        cell: (info) => info.getValue() || '-',
      }),
      columnHelper.accessor('created', {
        header: 'Created',
        cell: (info) => new Date(info.getValue()).toLocaleDateString(),
      }),
    ],
    []
  );

  const table = useReactTable({
    data: displayData,
    columns,
    getCoreRowModel: getCoreRowModel(),
  });

  if (isLoading) {
    return (
      <div className="rules-table-container">
        <div className="table-header">
          <h3>Transactions</h3>
        </div>
        <div className="loading">Loading transactions...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="rules-table-container">
        <div className="table-header">
          <h3>Transactions</h3>
        </div>
        <div className="error">Error loading transactions: {error.message}</div>
      </div>
    );
  }

  return (
    <div className="rules-page">
      <div className="action-bar-container">
        <div className="action-bar">
          <button
            className="btn btn-secondary"
            onClick={handleResetTransactions}
            disabled={resetTransactions.isPending}
          >
            {resetTransactions.isPending ? 'Resetting...' : 'Reset Transactions'}
          </button>
        </div>
      </div>

      <div className="rules-table-container">
        <div className="table-header">
          <h3>Transactions</h3>
        </div>
        <table className="rules-table">
          <thead>
            {table.getHeaderGroups().map((headerGroup) => (
              <tr key={headerGroup.id}>
                {headerGroup.headers.map((header) => (
                  <th key={header.id}>
                    {header.isPlaceholder
                      ? null
                      : flexRender(
                          header.column.columnDef.header,
                          header.getContext()
                        )}
                  </th>
                ))}
              </tr>
            ))}
          </thead>
          <tbody>
            {table.getRowModel().rows.map((row) => (
              <tr key={row.id}>
                {row.getVisibleCells().map((cell) => (
                  <td key={cell.id}>
                    {flexRender(cell.column.columnDef.cell, cell.getContext())}
                  </td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default TransactionsTable;
