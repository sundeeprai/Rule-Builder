import React, { useMemo, useState, useCallback } from 'react';
import {
  useReactTable,
  getCoreRowModel,
  flexRender,
  createColumnHelper,
} from '@tanstack/react-table';

import AddRuleModal, { RuleFormData } from './AddRuleModal';
import EditRuleModal from './EditRuleModal';
import { UpdateRule, useCreateRule, useUpdateRule, useDeleteRule, useApplyRule, useRules } from './queries/RuleQueuries';

type DisplayRule = {
  id: number;
  ruleName: string;
  active: boolean;
  description: string;
  type: string;
  created: string;
};

const columnHelper = createColumnHelper<DisplayRule>();

const RulesTable: React.FC = () => {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [isEditModalOpen, setIsEditModalOpen] = useState(false);
  const [selectedRule, setSelectedRule] = useState<UpdateRule | null>(null);

  const createRule = useCreateRule();
  const updateRule = useUpdateRule();
  const deleteRule = useDeleteRule();
  const applyRule = useApplyRule();

  const { data: rules = [], isLoading, error } = useRules();

  const displayData: DisplayRule[] = useMemo(() => {
    return rules.map((rule: UpdateRule) => ({
      id: rule.id || 0,
      ruleName: rule.name || 'Unnamed Rule',
      active: rule.isActive || false,
      description: rule.description || 'No description',
      type: rule.type || 'Unknown',
      created: rule.createAt || new Date().toISOString(),
    }));
  }, [rules]);

  const handleDeleteRule = useCallback((id: number, ruleName: string) => {
    if (window.confirm(`Are you sure you want to delete rule "${ruleName}"?`)) {
      deleteRule.mutate(id, {
        onSuccess: () => {
          console.log('Rule deleted successfully');
        },
        onError: (error) => {
          alert(`Error deleting rule: ${error.message}`);
        },
      });
    }
  }, [deleteRule]);

  const handleApplyRule = useCallback((id: number, ruleName: string) => {
    if (window.confirm(`Apply rule "${ruleName}"?`)) {
      applyRule.mutate({ ruleId: id }, {
        onSuccess: () => {
          alert('Rule applied successfully!');
        },
        onError: (error) => {
          alert(`Error applying rule: ${error.message || 'Unknown error'}`);
        },
      });
    }
  }, [applyRule]);

  const handleEditRule = useCallback((id: number) => {
    const rule = rules.find((r) => r.id === id);
    if (rule) {
      setSelectedRule(rule);
      setIsEditModalOpen(true);
    }
  }, [rules]);

  const columns = useMemo(
    () => [
      columnHelper.accessor('ruleName', {
        header: 'Rule Name',
        cell: (info) => info.getValue(),
      }),
      columnHelper.accessor('active', {
        header: 'Active',
        cell: (info) => (
          <span className={`status ${info.getValue() ? 'active' : 'inactive'}`}>
            {info.getValue() ? 'Yes' : 'No'}
          </span>
        ),
      }),
      columnHelper.accessor('description', {
        header: 'Description',
        cell: (info) => info.getValue(),
      }),
      columnHelper.accessor('type', {
        header: 'Type',
        cell: (info) => (
          <span className={`type-badge ${info.getValue().toLowerCase()}`}>
            {info.getValue()}
          </span>
        ),
      }),
      columnHelper.accessor('created', {
        header: 'Created',
        cell: (info) => new Date(info.getValue()).toLocaleDateString(),
      }),
      columnHelper.display({
        id: 'actions',
        header: 'Actions',
        cell: (info) => (
          <div className="action-buttons">
            <button
              className="btn btn-sm btn-primary"
              onClick={() => handleEditRule(info.row.original.id)}
              title="Edit Rule"
            >
              Edit
            </button>
            <button
              className="btn btn-sm btn-success"
              onClick={() => handleApplyRule(info.row.original.id, info.row.original.ruleName)}
              disabled={applyRule.isPending}
              title="Apply Rule"
            >
              Apply
            </button>
            <button
              className="btn btn-sm btn-danger"
              onClick={() => handleDeleteRule(info.row.original.id, info.row.original.ruleName)}
              disabled={deleteRule.isPending}
              title="Delete Rule"
            >
              Delete
            </button>
          </div>
        ),
      }),
    ],
    [deleteRule.isPending, applyRule.isPending, handleEditRule, handleApplyRule, handleDeleteRule]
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
          <h3>Rules Management</h3>
        </div>
        <div className="loading">Loading rules...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="rules-table-container">
        <div className="table-header">
          <h3>Rules Management</h3>
        </div>
        <div className="error">Error loading rules: {error.message}</div>
      </div>
    );
  }

  const handleAddRule = () => {
    setIsModalOpen(true);
  };

  const handleCloseModal = () => {
    setIsModalOpen(false);
  };

  const handleSubmitRule = (ruleData: RuleFormData) => {
    createRule.mutate(ruleData, {
      onSuccess: () => {
        setIsModalOpen(false);
      },
      onError: (error) => {
        console.error('Error adding rule:', error);
      },
    });
  };

  const handleCloseEditModal = () => {
    setIsEditModalOpen(false);
    setSelectedRule(null);
  };

  const handleSubmitEditRule = (id: number, ruleData: RuleFormData) => {
    updateRule.mutate({ id, data: ruleData }, {
      onSuccess: () => {
        setIsEditModalOpen(false);
        setSelectedRule(null);
      },
      onError: (error) => {
        console.error('Error updating rule:', error);
      },
    });
  };

  return (
    <div className="rules-page">
      <div className="action-bar-container">
        <div className="action-bar">
          <button className="btn btn-primary" onClick={handleAddRule}>
            Add Rule
          </button>
        </div>
      </div>

      <div className="rules-table-container">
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

      <AddRuleModal
        isOpen={isModalOpen}
        onClose={handleCloseModal}
        onSubmit={handleSubmitRule}
      />

      <EditRuleModal
        isOpen={isEditModalOpen}
        onClose={handleCloseEditModal}
        onSubmit={handleSubmitEditRule}
        rule={selectedRule}
      />
    </div>
  );
};

export default RulesTable;